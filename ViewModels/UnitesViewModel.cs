using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Runtime.ConstrainedExecution;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Threading;
using Windows.System;
using static RobotCommunicationService;

namespace HMI_kuka.ViewModels;

public partial class UnitesViewModel : ObservableObject, IRecipient<VariableUpdateMessage>, IDisposable
{
    private readonly RobotCommunicationService _robotService;

    /*public UnitesViewModel(RobotCommunicationService robotService)
    {
        _robotService = robotService;
        InitialiserSystemes();
        _ = InitRobotCommunicationAsync();

        // Abonnement au message de changement d'état de connexion
        WeakReferenceMessenger.Default.Register<RobotConnectionChangeMessage>(this, (r, msg) =>
        {
            if (msg.Value) // Si reconnecté
            {
                _ = InitRobotCommunicationAsync();
            }
            else // Si déconnecté
            {
                ResetAllIndicators();
            }
        });
    }*/

    public UnitesViewModel(RobotCommunicationService robotService)
    {
        _robotService = robotService;
        InitialiserSystemes();                       // juste création des objets
        WeakReferenceMessenger.Default.Register<VariableUpdateMessage>(this);
    }

    public void Receive(VariableUpdateMessage msg)
    {
        HandleVariableUpdate(msg.Variable, msg.Value.Value);
    }

    private readonly Dictionary<RobotVariable, IndicateurViewModel> _allIndicatorsMap = new();

    [ObservableProperty]
    private SystemeViewModel _systemeSelectionne;

    [ObservableProperty]
    private string _imageSysteme = string.Empty;

    public ObservableCollection<SystemeViewModel> Systemes { get; } = new();

    /// <summary>
    /// Fonction utilitaire pour créer et mapper un IndicateurViewModel
    /// </summary>
    private void AddIndicator(SystemeViewModel systeme, string nom, string key, double x, double y)
    {
        if (!Enum.TryParse(key, out RobotVariable variableKey))
        {
            Console.WriteLine($"Erreur de parsing de l'énumération : {key}. Vérifiez RobotVariables.cs.");
            return;
        }

        var indicator = new IndicateurViewModel
        {
            Nom = nom,
            C3VariableKey = key,
            VariableEnumKey = variableKey, // Utilisé par le Polling
            PositionX = x,
            PositionY = y,
            EstActif = false // État par défaut avant la première lecture
        };
        systeme.Indicateurs.Add(indicator);
        _allIndicatorsMap.Add(variableKey, indicator);
    }

    private void InitialiserSystemes()
    {
        Systemes.Clear();
        _allIndicatorsMap.Clear();

        // Émerisage
        var emerisage = new SystemeViewModel
        {
            Nom = "Unité d'Émerisage",
            ImagePath = "\\Images\\emeri.jpg",
        };
        AddIndicator(emerisage, "Système émerisage", "I_AddSysEmerisage", 50, 50);
        AddIndicator(emerisage, "Galet S1", "I_CptGaletS1", 150, 100);
        AddIndicator(emerisage, "Galet S2", "I_CptGaletS2", 250, 150);
        AddIndicator(emerisage, "Vérin disque avant", "I_CapAvVerindisque", 350, 100);
        AddIndicator(emerisage, "Vérin disque arrière", "I_CapArVerindisque", 450, 150);
        AddIndicator(emerisage, "Blocage avant", "I_CapAvBlocage", 100, 200);
        AddIndicator(emerisage, "Blocage arrière", "I_CapArBlocage", 200, 250);
        AddIndicator(emerisage, "Moteur disque", "O_V_Moteurdisc", 300, 200);
        AddIndicator(emerisage, "Sens rotation", "O_V_sensrotationEmir", 400, 250);
        AddIndicator(emerisage, "Variateur", "O_V_ActvVariateurEmir", 500, 200);

        // Convoyeur (Unité de déchargement) 
        var convoyeur = new SystemeViewModel
        {
            Nom = "Unité de déchargement",
            ImagePath = "\\Images\\dechargement.jpg",
        };
        AddIndicator(convoyeur, "Système déchargement", "I_AddSysDechargement", 100, 80);
        AddIndicator(convoyeur, "Moteur convoyeur", "O_V_MoteurConvoyeur", 300, 180);

        // Système Découpe Scie 
        var decoupeScie = new SystemeViewModel
        {
            Nom = "Découpe Scie",
            ImagePath = "\\Images\\disque.jpg",
        };
        AddIndicator(decoupeScie, "Système découpe", "I_AddSysDecoupagescie", 150, 100);
        AddIndicator(decoupeScie, "Moteur scie", "O_V_MoteurScie", 350, 200);

        // Système Scie à Ruban
        var scieRuban = new SystemeViewModel
        {
            Nom = "Scie à Ruban",
            ImagePath = "\\Images\\Rub.jpg",
        };
        AddIndicator(scieRuban, "Ruban scie", "I_CptRubanScie", 150, 140);
        AddIndicator(scieRuban, "Tendeur ruban", "I_CptTendeurRuban", 350, 220);

        // Plateaux 
        var plateaux = new SystemeViewModel
        {
            Nom = "Unité de Chargement",
            ImagePath = "\\Images\\plateaux.jpg",
        };
        AddIndicator(plateaux, "Capteur Avant Plateau 1", "I_Cptavantplateau1", 100, 100);
        AddIndicator(plateaux, "Capteur Arrière Plateau 1", "I_CptArrierePlateau1", 100, 200);
        AddIndicator(plateaux, "Capteur Avant Plateau 2", "I_CptAvantPlateau2", 200, 100);
        AddIndicator(plateaux, "Capteur Arrière Plateau 2", "I_CptArrierePlateau2", 200, 200);
        AddIndicator(plateaux, "Capteur Avant Plateau 3", "I_CptAvantPlateau3", 300, 100);
        AddIndicator(plateaux, "Capteur Arrière Plateau 3", "I_CptArrierePlateau3", 300, 200);
        AddIndicator(plateaux, "Capteur Avant Plateau 4", "I_CptAvantPlateau4", 400, 100);
        AddIndicator(plateaux, "Capteur Arrière Plateau 4", "I_CptArrierePlateau4", 400, 200);
        AddIndicator(plateaux, "Capteur Avant Séparateur", "I_CptAvantSep", 500, 100);
        AddIndicator(plateaux, "Capteur Arrière Séparateur", "I_CptArrieresep", 500, 200);


        // Système Général
        var systemeGeneral = new SystemeViewModel
        {
            Nom = "Système Général",
            ImagePath = "\\Images\\systeme.jpg",
        };
        AddIndicator(systemeGeneral, "Voyant défaut", "O_V_VoyDefaut", 150, 100);
        AddIndicator(systemeGeneral, "Relais sécurité", "O_V_ActvRelaissecurite", 350, 150);
        AddIndicator(systemeGeneral, "Mise sous pression", "O_V_MiseSousPression", 550, 100);

        Systemes.Add(emerisage);
        Systemes.Add(convoyeur);
        Systemes.Add(decoupeScie);
        Systemes.Add(scieRuban);
        Systemes.Add(plateaux);
        Systemes.Add(systemeGeneral);

        SystemeSelectionne = Systemes.Count > 0 ? Systemes[0] : null;
        ImageSysteme = SystemeSelectionne?.ImagePath ?? string.Empty;
    }

    private void HandleVariableUpdate(RobotVariable variable, string value)
    {
        if (_allIndicatorsMap.TryGetValue(variable, out var indicator))
        {
            bool isActive = false;

            // Logique de conversion robuste pour "TRUE", "FALSE" et les nombres (0/1)
            if (bool.TryParse(value, out bool boolValue))
            {
                isActive = boolValue;
            }
            else if (int.TryParse(value, out int intValue))
            {
                isActive = intValue > 0;
            }
            else if (string.Equals(value, "TRUE", StringComparison.OrdinalIgnoreCase))
            {
                isActive = true;
            }

            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                indicator.EstActif = isActive;
            });

        }
    }


    private async Task InitRobotCommunicationAsync()
    {
        if (_robotService.IsConnected)
        {
            var variablesToPoll = _allIndicatorsMap.Keys.ToList(); 
            Console.WriteLine($"Démarrage du polling pour {variablesToPoll.Count} variables");

            // Vérifier que HandleVariableUpdate est bien appelé
            await _robotService.StartPolling(variablesToPoll, HandleVariableUpdate);
        }
        await Task.CompletedTask;
    }

    public IRelayCommand SelectionnerSystemeCommand => new RelayCommand<SystemeViewModel>(SelectionnerSysteme);

    private void SelectionnerSysteme(SystemeViewModel systeme)
    {
        if (systeme != null)
        {
            SystemeSelectionne = systeme;
            ImageSysteme = systeme.ImagePath;
        }
    }

    /// <summary>
    /// Assure la déconnexion et l'arrêt de la tâche de surveillance lors de la fermeture.
    /// </summary>
    public void Dispose()
    {
        // Le RobotCommunicationService gère l'arrêt du Polling dans sa méthode Disconnect/Dispose
        _robotService?.Disconnect();
        _robotService?.Dispose();
    }

    private void ResetAllIndicators()
    {
        foreach (var indicator in _allIndicatorsMap.Values)
        {
            indicator.EstActif = false;
        }
    }
}

public partial class SystemeViewModel : ObservableObject
{
    [ObservableProperty]
    private string _nom = string.Empty;

    [ObservableProperty]
    private string _imagePath = string.Empty;

    [ObservableProperty]
    private ObservableCollection<IndicateurViewModel> _indicateurs = new();
}

public partial class IndicateurViewModel : ObservableObject
{
    [ObservableProperty]
    private string _nom = string.Empty;

    [ObservableProperty]
    private string _c3VariableKey = string.Empty;

    public RobotVariable VariableEnumKey { get; set; }

    [ObservableProperty]
    private double _positionX;

    [ObservableProperty]
    private double _positionY;

    public SolidColorBrush Couleur => EstActif
        ? new SolidColorBrush(System.Windows.Media.Colors.Green)
        : new SolidColorBrush(System.Windows.Media.Colors.Red);

    [ObservableProperty]
    private bool _estActif = false;

    partial void OnEstActifChanged(bool value)
    {
        OnPropertyChanged(nameof(Couleur));
    }
}