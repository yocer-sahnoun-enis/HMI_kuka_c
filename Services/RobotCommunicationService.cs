using C3SharpInterface;
using C3SharpInterface.Requests;
using C3SharpInterface.Responses;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using ControlzEx.Standard;
using HMI_kuka.Models;
using HMI_kuka.Services;
using HMI_kuka.ViewModels;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Printing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Windows.Media.Protection.PlayReady;

public class RobotCommunicationService : IRobotPrimitives, IDisposable
{
    private AsyncClient _client = new();
    private readonly RobotTasks _tasks;
    private readonly SemaphoreSlim _communicationLock = new SemaphoreSlim(1, 1);
    private readonly DefautDetectionService _defautDetectionService;
    private readonly AlarmeDataService _alarmeDataService = new AlarmeDataService();

    private readonly System.Timers.Timer _connectionMonitorTimer;
    private bool _lastConnectionState = true;

    private bool _connectionLossAlreadyShown = false;

    private const string KUKA_IP = "172.31.1.147";
    private const int KUKA_PORT = 7000;

    private static readonly IReadOnlyDictionary<RobotVariable, string> RobotVariableAddressMap = new Dictionary<RobotVariable, string>
    {
        { RobotVariable.I_AddSysEmerisage,  "$IN[329]" },
        { RobotVariable.I_CptGaletS1,     "$IN[332]" },
        { RobotVariable.I_CptGaletS2,     "$IN[333]" },
        { RobotVariable.I_CapAvVerindisque,  "$IN[334]" },
        { RobotVariable.I_CapArVerindisque,  "$IN[335]" },
        { RobotVariable.I_CapAvBlocage,    "$IN[336]" },
        { RobotVariable.I_CapArBlocage,    "$IN[337]" },
        { RobotVariable.I_AddSysDechargement, "$IN[331]" },
        { RobotVariable.I_AddSysDecoupagescie, "$IN[330]" },
        { RobotVariable.I_CptRubanScie,     "$IN[328]" },
        { RobotVariable.I_CptTendeurRuban,  "$IN[315]" },
        { RobotVariable.I_Cptavantplateau1,  "$IN[316]" },
        { RobotVariable.I_CptArrierePlateau1, "$IN[317]" },
        { RobotVariable.I_CptAvantPlateau2,  "$IN[318]" },
        { RobotVariable.I_CptArrierePlateau2, "$IN[319]" },
        { RobotVariable.I_CptAvantPlateau3,  "$IN[320]" },
        { RobotVariable.I_CptArrierePlateau3, "$IN[321]" },
        { RobotVariable.I_CptAvantPlateau4,  "$IN[322]" },
        { RobotVariable.I_CptArrierePlateau4, "$IN[323]" },
        { RobotVariable.I_CptAvantSep,     "$IN[324]" },
        { RobotVariable.I_CptArrieresep,    "$IN[325]" },
        { RobotVariable.O_V_Moteurdisc,     "$OUT[306]" },
        { RobotVariable.O_V_sensrotationEmir, "$OUT[307]" },
        { RobotVariable.O_V_ActvVariateurEmir, "$OUT[308]" },
        { RobotVariable.O_V_MoteurConvoyeur, "$OUT[303]" },
        { RobotVariable.O_V_MoteurScie,     "$OUT[302]" },
        { RobotVariable.O_V_VoyDefaut,     "$OUT[301]" },
        { RobotVariable.O_V_ActvRelaissecurite,"$OUT[309]" },
        { RobotVariable.O_V_MiseSousPression, "$OUT[310]" },

        { RobotVariable.NumArticle,             "NumArticle" },
        { RobotVariable.Quantity,               "Quantity" },

        { RobotVariable.NombrePiecesTraitees, "nombre_pieces" },
        { RobotVariable.TempsCycle,           "temps_cycle" },
        { RobotVariable.ValeurCadence,        "cadence" },

        { RobotVariable.EtatRobot, "Robot_STATE" },
        { RobotVariable.ModeAUTO, "$AUT" },
        { RobotVariable.ModeEXT, "$EXT" },
        { RobotVariable.ModeT1, "$T1" },
        { RobotVariable.ModeT2, "$T2" },
        { RobotVariable.CommandeStartStop, "StartStop_Cmd" },
        { RobotVariable.TableauDefauts, "defaut[,]" },

        { RobotVariable.MoveEnable,     "$MOVE_ENABLE" },
        { RobotVariable.SafetyGate,     "$IN[1026]"    },
        { RobotVariable.ProgState,      "$PRO_STATE"   },
        { RobotVariable.DrivesReady,   "$DRIVES_ON"   },
        { RobotVariable.OnPath,        "$ON_PATH"     },
        { RobotVariable.ProgramActive, "$PRO_ACT"     },
        { RobotVariable.CollisionDetected, "$COLLISION" },

    };

    private bool _faultPollingActive = false;

    public bool IsConnected => _client.IsConnected;

    public RobotCommunicationService()
    {
        var alarmeDataService = new AlarmeDataService();
        var defautDataService = new DefautDataService();
        _defautDetectionService = new DefautDetectionService(alarmeDataService, defautDataService);

        _tasks = new RobotTasks(this);

        // Timer de surveillance de connexion globale
        _connectionMonitorTimer = new System.Timers.Timer(2000); // Vérifier toutes les 2 secondes
        _connectionMonitorTimer.Elapsed += async (s, e) => await MonitorConnectionAsync();
        _connectionMonitorTimer.Start();

    }

    public async Task<T> Get<T>(string dataName)
    {
        try
        {
            await _communicationLock.WaitAsync();

            VariableValueResponse valueResponse = null;
            for (int i = 0; i < 10; i++)
            {
                valueResponse = await _client.SendRequestAsync(new ReadVariableRequest(dataName, true)) as VariableValueResponse;

                if (valueResponse != null && valueResponse.Success /*&& !string.IsNullOrEmpty(valueResponse.Value?.ToString())*/)
                {
                    return (T)Convert.ChangeType(valueResponse.Value, typeof(T));
                }

                await Task.Delay(100);
            }

            throw new Exception($"Failed to get valid data for '{dataName}' after multiple attempts.");
        }
        catch (Exception ex)
        {
            Log.Error(ex.Message, ex);
            throw; // Re-throw the exception to ensure it propagates
        }
        finally
        {
            _communicationLock.Release();
        }
    }

    public async Task<TaskState> StartTask(string taskName, CancellationToken cancellationToken)
    {
        var timeout = TimeSpan.FromSeconds(5);
        try
        {
            bool drivesReady = await Get<bool>("$DRIVES_ON");
            string programState = await Get<string>("$PRO_STATE");

            // Stop and cancel the current program if not free
            if (programState != "#P_FREE")
            {
                ProgramControlResponse stopResponse = await StopAndCancelProgram();
                if (stopResponse == null)
                {
                    return TaskState.Failed;
                }
            }
            // Ensure drives are ready
            if (!drivesReady)
            {
                // TODO: Add drives activation method
            }

            while (programState == "#P_FREE" && !cancellationToken.IsCancellationRequested)
            {
                ProgramControlRequest selectRequest = new ProgramControlRequest(ProgramControl.Select, $"KRC:\\R1\\Program\\Action\\Operation\\06_Initialisation\\{taskName}");

                if (!await _communicationLock.WaitAsync(timeout))  // Timeout of 5 seconds
                {
                    throw new TimeoutException("Failed to acquire lock within the timeout period (5 seconds).");
                }

                try
                {
                    ProgramControlResponse selectResponse = await _client.SendRequestAsync(selectRequest) as ProgramControlResponse;
                }
                finally
                {
                    _communicationLock.Release();  // Ensure lock is released in case of error
                }

                await Task.Delay(1500, cancellationToken);
                programState = await Get<string>("$PRO_STATE");
            }

            ProgramControlRequest startRequest = new ProgramControlRequest(ProgramControl.Start, 1);

            bool onpath = false;
            while ((!onpath && await Get<string>("$PRO_STATE") != "#P_END") && !cancellationToken.IsCancellationRequested)
            {
                if (!await _communicationLock.WaitAsync(timeout))  // Timeout of 5 seconds
                {
                    throw new TimeoutException("Failed to acquire lock within the timeout period (5 seconds).");
                }

                try
                {
                    ProgramControlResponse startResponse = await _client?.SendRequestAsync(startRequest) as ProgramControlResponse;
                }
                finally
                {
                    _communicationLock.Release();  // Ensure lock is released in case of error
                }

                onpath = await Get<bool>("$ON_PATH");
                await Task.Delay(150, cancellationToken);
                if (await Get<string>("$PRO_STATE") == "#P_FREE")
                {
                    return TaskState.Completed;
                }
            }

            bool programActive = true;
            while (programActive && !cancellationToken.IsCancellationRequested)
            {
                if (!await _communicationLock.WaitAsync(timeout))  // Timeout of 5 seconds
                {
                    throw new TimeoutException("Failed to acquire lock within the timeout period (5 seconds).");
                }

                try
                {
                    ProgramControlResponse startResponse = await _client?.SendRequestAsync(startRequest) as ProgramControlResponse;
                }
                finally
                {
                    _communicationLock.Release();  // Ensure lock is released in case of error
                }

                programActive = await Get<bool>("$PRO_ACT");
                await Task.Delay(250, cancellationToken);
            }

            //wait here while the program is still running on the robot side
            while (programState != "#P_FREE" && programState != "#P_END" && !cancellationToken.IsCancellationRequested && programState != "#P_STOP")
            {
                programState = await Get<string>("$PRO_STATE");
                await Task.Delay(150, cancellationToken);
            }

            if (await Get<bool>("$COLLISION"))
            {
                throw new Exception("robot collision");
            }

            ProgramControlRequest cancelRequest = new ProgramControlRequest(ProgramControl.Cancel, 1);
            if (!await _communicationLock.WaitAsync(timeout))  // Timeout of 5 seconds
            {
                throw new TimeoutException("Failed to acquire lock within the timeout period (5 seconds).");
            }

            try
            {
                ProgramControlResponse controlResponse = await _client?.SendRequestAsync(cancelRequest) as ProgramControlResponse;
            }
            finally
            {
                _communicationLock.Release();  // Ensure lock is released
            }

            await StopAndCancelProgram();

            //TaskState = TaskState.Completed;

            return TaskState.Completed;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error starting task.");
            throw;
        }
        finally
        {
            await StopAndCancelProgram();
        }
    }

    public async Task<ProgramControlResponse> StopAndCancelProgram()
    {
        ProgramControlRequest stopRequest = new ProgramControlRequest(ProgramControl.Stop, 1);

        await _communicationLock.WaitAsync();  // Wait for access
        ProgramControlResponse stopResponse = await _client?.SendRequestAsync(stopRequest) as ProgramControlResponse;
        _communicationLock.Release();

        string programState = await Get<string>("$PRO_STATE");
        
        if (programState == "#P_STOP")
        {
            ProgramControlRequest cancelRequest = new ProgramControlRequest(ProgramControl.Cancel, 1);

            await _communicationLock.WaitAsync();  // Wait for access
            ProgramControlResponse cancelResponse = await _client?.SendRequestAsync(cancelRequest) as ProgramControlResponse;
            _communicationLock.Release();

            return cancelResponse;
        }
        return null;
    }
    
    private void NotifyReconnectionSuccess()
    {
        var alarme = new HMI_kuka.Models.Alarme
        {
            Temps = DateTime.Now,
            Message = "INFO: Reconnexion robot réussie",
            Description = "La communication avec le robot KUKA a été rétablie avec succès. " +
                         "Toutes les fonctions sont maintenant disponibles.",
            Source = "Système de Communication"
        };

        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            WeakReferenceMessenger.Default.Send(new NewAlarmeAddedMessage());
            WeakReferenceMessenger.Default.Send(new RobotConnectionChangeMessage(true));
        });
    }

    private readonly object _lossLock = new object();

    private async Task MonitorConnectionAsync()
    {
        bool current = IsConnected;

        if (_lastConnectionState && !current)  
        {
            lock (_lossLock)
            {
                if (!_connectionLossAlreadyShown)   
                {
                    _connectionLossAlreadyShown = true;
                    NotifyConnectionLost();         
                }
            }
        }

        if (!_lastConnectionState && current)    
        {
            lock (_lossLock)
            {
                if (_connectionLossAlreadyShown)
                {
                    _connectionLossAlreadyShown = false;
                    NotifyReconnectionSuccess();
                }
            }
        }

        _lastConnectionState = current;
    }

    public async Task<bool> ConnectAsync(string ipAddress, int port)
    {
        bool success = false;
        bool oldState = IsConnected;

        await _communicationLock.WaitAsync().ConfigureAwait(false);
        try
        {
            if (!IPAddress.TryParse(ipAddress, out var ip))
                throw new ArgumentException($"Adresse IP invalide : {ipAddress}");

            // Déconnexion et réaffectation
            if (_client.IsConnected)
            {
                try { _client.Disconnect(); } catch { }
            }
            _client.Dispose();
            _client = new AsyncClient();

            await _client.ConnectAsync(ip, port).ConfigureAwait(false);
            success = _client.IsConnected;

            // Démarrer le timer de surveillance seulement après une connexion réussie
            if (success && !_connectionMonitorTimer.Enabled)
            {
                _connectionMonitorTimer.Start();
                _lastConnectionState = true; // Initialiser l'état
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Erreur de connexion C3: {ex.Message}");
        }
        finally
        {
            _communicationLock.Release();
        }

        if (success != oldState)
        {
            WeakReferenceMessenger.Default.Send(new RobotConnectionChangeMessage(success));
        }

        return success;
    }

    public void Disconnect()
    {
        if (!IsConnected) return;

        try
        {
            _tasks.StopPolling();
            _client.Disconnect();
            _faultPollingActive = false;
            _connectionLossAlreadyShown = false;
            WeakReferenceMessenger.Default.Send(new RobotConnectionChangeMessage(false));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la déconnexion C3: {ex.Message}");
        }
    }

    // --- Façade vers RobotTasks ---
    public Task StartPolling(IEnumerable<RobotVariable> variablesToPoll, Action<RobotVariable, string> onVariableRead)
        => _tasks.StartPollingTask(variablesToPoll, onVariableRead);

    public async Task<Dictionary<RobotVariable, string>> ReadVariablesAsync(IEnumerable<RobotVariable> variables)
    {
        if (!await EnsureConnectedAsync().ConfigureAwait(false))
        {
            Console.WriteLine("ReadVariablesAsync: Robot non connecté (échec de la reconnexion).");
            return new Dictionary<RobotVariable, string>();
        }

        var variablesToRead = variables.Where(v => RobotVariableAddressMap.ContainsKey(v)).ToList();

        if (!variablesToRead.Any())
        {
            return new Dictionary<RobotVariable, string>();
        }

        var results = new Dictionary<RobotVariable, string>();
        bool acquiredLock = false;

        try
        {
            acquiredLock = await _communicationLock.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(false);

            if (!acquiredLock)
            {
                Console.WriteLine("Échec de l'acquisition du verrou de communication pour la lecture.");
                return null;
            }

            foreach (var variable in variablesToRead)
            {
                string address = RobotVariableAddressMap[variable];

                try
                {
                    var request = new ReadVariableRequest(address, true);
                    var response = await _client.SendRequestAsync(request).ConfigureAwait(false) as VariableValueResponse;

                    if (response != null && response.Success)
                    {
                        string value = response.Value ?? "false";
                        results[variable] = value;
                    }
                    else
                    {
                        results[variable] = "false";
                        Console.WriteLine($" {variable} ({address}): réponse échouée ou nulle.");
                    }
                }
                catch (Exception ex)
                {
                    results[variable] = "false";
                    Console.WriteLine($" Erreur lecture {address}: {ex.Message}");
                }
            }

            return results;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERREUR GLOBALE ReadVariablesAsync: {ex.Message}");
            return null;
        }
        finally
        {
            if (acquiredLock)
            {
                _communicationLock.Release();
            }
        }
    }


    /* public async Task StartDefautMonitoring()
     {
         var defautVariables = new List<RobotVariable> { RobotVariable.TableauDefauts };

         await _tasks.StartPollingTask(defautVariables, (variable, value) =>
         {
             if (variable == RobotVariable.TableauDefauts)
             {
                 Console.WriteLine($"DONNÉES DÉFAUTS REÇUES:");
                 Console.WriteLine($"   Longueur: {value?.Length} caractères");
                 Console.WriteLine($"   Contenu: {value}");
                 Console.WriteLine($"   Vide: {string.IsNullOrEmpty(value)}");

                 _defautDetectionService.ProcessDefautTable(value);
             }
         });
     }*/

    public async Task EnsureFaultPollingStarted()
    {
        if (_faultPollingActive) return;
        _faultPollingActive = true;

        var vars = new List<RobotVariable>
    {
        RobotVariable.EtatRobot,
        RobotVariable.ModeAUTO,
        RobotVariable.ModeEXT,
        RobotVariable.ModeT1,
        RobotVariable.ModeT2,
        RobotVariable.NombrePiecesTraitees,
        RobotVariable.TempsCycle,
        RobotVariable.ValeurCadence,

        RobotVariable.I_AddSysEmerisage,
        RobotVariable.I_CptGaletS1,
        RobotVariable.I_CptGaletS2,
        RobotVariable.I_CapAvVerindisque,
        RobotVariable.I_CapArVerindisque,
        RobotVariable.I_CapAvBlocage,
        RobotVariable.I_CapArBlocage,
        RobotVariable.O_V_Moteurdisc,
        RobotVariable.O_V_sensrotationEmir,
        RobotVariable.O_V_ActvVariateurEmir,
        RobotVariable.I_AddSysDechargement,
        RobotVariable.O_V_MoteurConvoyeur,
        RobotVariable.I_AddSysDecoupagescie,
        RobotVariable.O_V_MoteurScie,
        RobotVariable.I_CptRubanScie,
        RobotVariable.I_CptTendeurRuban,
        RobotVariable.I_Cptavantplateau1,
        RobotVariable.I_CptArrierePlateau1,
        RobotVariable.I_CptAvantPlateau2,
        RobotVariable.I_CptArrierePlateau2,
        RobotVariable.I_CptAvantPlateau3,
        RobotVariable.I_CptArrierePlateau3,
        RobotVariable.I_CptAvantPlateau4,
        RobotVariable.I_CptArrierePlateau4,
        RobotVariable.I_CptAvantSep,
        RobotVariable.I_CptArrieresep,
        RobotVariable.O_V_VoyDefaut,
        RobotVariable.O_V_ActvRelaissecurite,
        RobotVariable.O_V_MiseSousPression,

        RobotVariable.TableauDefauts
    };

        await _tasks.StartPollingTask(vars, (v, val) =>
        {
            if (v == RobotVariable.TableauDefauts)
            {
                _defautDetectionService.ProcessDefautTable(val);
                return;
            }

            WeakReferenceMessenger.Default.Send(new VariableUpdateMessage(v, new VariableValue(val)));
        });
    }
    public async Task<bool> WriteVariableAsync(RobotVariable variable, string value)
    {
        if (!RobotVariableAddressMap.TryGetValue(variable, out var address)) return false;

        // Gérer la déconnexion/reconnexion avant d'acquérir le verrou pour l'écriture
        if (!IsConnected)
        {
            Console.WriteLine($"Connexion perdue. Tentative de reconnexion pour l'écriture de {address}...");

            // ConnectAsync prend son propre verrou, on peut l'appeler ici sans double-verrouillage
            bool reconnected = await ConnectAsync(KUKA_IP, KUKA_PORT).ConfigureAwait(false);

            if (!reconnected)
            {
                Console.WriteLine($"Échec d'écriture: Reconnexion échouée pour {address}.");
                return false;
            }
            Console.WriteLine("Reconnexion réussie. Tentative d'écriture...");
        }
        await _communicationLock.WaitAsync().ConfigureAwait(false);
        try
        {
            if (!IsConnected)
            {
                Console.WriteLine($"Échec d'écriture: Connexion perdue juste avant l'envoi.");
                return false;
            }

            var request = new WriteVariableRequest(address, value);
            var response = await _client.SendRequestAsync(request).ConfigureAwait(false) as VariableValueResponse;

            return response?.Success == true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Erreur d'écriture C3: {ex.Message}");
            return false;
        }
        finally
        {
            _communicationLock.Release();
        }
    }

    public void Dispose()
    {
        try
        {
            _tasks?.Dispose();
            Disconnect();
            _communicationLock?.Dispose();
            _client?.Dispose();
            _connectionMonitorTimer?.Stop();
            _connectionMonitorTimer?.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la libération des ressources : {ex.Message}");
        }
        finally
        {
            GC.SuppressFinalize(this);
        }
    }

    public Task<TaskState> ExecuteC3TaskAsync(string taskName, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// S'assure que la connexion avec le robot est établie.
    /// Si elle est déjà connectée, retourne true.
    /// Sinon, tente de se reconnecter en utilisant KUKA_IP et KUKA_PORT.
    /// </summary>
    /// <returns>True si la connexion est établie ou rétablie, False sinon.</returns>
    private async Task<bool> EnsureConnectedAsync()
    {
        if (IsConnected)
        {
            return true;
        }

        Console.WriteLine($"Connexion perdue. Tentative de reconnexion automatique à {KUKA_IP}:{KUKA_PORT}...");

        bool reconnected = await ConnectAsync(KUKA_IP, KUKA_PORT).ConfigureAwait(false);

        if (!reconnected)
        {
            Console.WriteLine($"Échec de la reconnexion.");
            return false;
        }

        Console.WriteLine("Reconnexion réussie.");
        return true;
    }

    private void NotifyConnectionLost()
    {
        // Vérifier si on est vraiment déconnecté avant d'afficher l'erreur
        if (IsConnected)
        {
            Console.WriteLine("NotifyConnectionLost: Connexion rétablie avant affichage de l'alerte. Annulation.");
            return;
        }

        // Sauvegarder l'alarme dans la base de données avec un message détaillé
        var alarme = new HMI_kuka.Models.Alarme
        {
            Temps = DateTime.Now,
            Message = "ERREUR: Déconnexion du robot KUKA",
            Description = "La communication avec le robot a été interrompue. " +
                         "Vérifiez: " +
                         "1. La connexion réseau (172.31.1.147:7000) " +
                         "2. L'alimentation du robot " +
                         "3. Le câble Ethernet " +
                         "4. Les paramètres de communication",
            Source = "Système de Communication Robot"
        };
        _alarmeDataService.Add(alarme);

        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            WeakReferenceMessenger.Default.Send(new NewAlarmeAddedMessage());

            // Vérifier une dernière fois avant d'afficher la fenêtre
            if (!IsConnected)
            {
                // Affichage de la fenêtre d'alerte
                var window = new HMI_kuka.Views.MessageWindow(
                    "DÉCONNEXION ROBOT DÉTECTÉE\n\n" +
                    "• Source: Robot KUKA (172.31.1.147:7000)\n" +
                    "• Problème: Communication interrompue\n" +
                    "• Action: Vérifier la connexion réseau et l'état du robot");
                window.ShowDialog();
            }

            WeakReferenceMessenger.Default.Send(new RobotConnectionChangeMessage(false));
        });
    }

    public async Task RestartDefautMonitoring()
    {
        _tasks.StopPolling();
        // await StartDefautMonitoring();
        await EnsureFaultPollingStarted();
    }

    public class RobotConnectionChangeMessage : ValueChangedMessage<bool>
    {
        public RobotConnectionChangeMessage(bool isConnected) : base(isConnected) { }
    }
}