using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using HMI_kuka.Models;
using HMI_kuka.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Timers;
using System;
using System.Windows.Input;
namespace HMI_kuka.ViewModels;
using System.Threading;
using System.Threading.Tasks;
using HMI_kuka.Views;
using static RobotCommunicationService;


public partial class accueilViewModel : ObservableObject,
    IRecipient<VariableUpdateMessage>,
    IRecipient<RobotCommunicationService.RobotConnectionChangeMessage>
{


    private readonly RobotCommunicationService _robotService;
    private readonly System.Timers.Timer _timer;
    private readonly gestionArticlesViewModel _gestionArticlesVM;
    private string _nomUtilisateur = string.Empty;
    private string _motDePasse = string.Empty;
    private Article _articleSelectionne;
    private Article _articleActuel;
    private readonly UtilisateurDataService _utilisateurService = new UtilisateurDataService();
    private System.Timers.Timer _adminLogoutTimer;
    private bool _estConnecte = false;
    private int _nombrePiecesTraitees = 0;
    private double _tempsCycle = 0.0;
    private int _valeurCadence = 0;
    private bool _estPopupOuvert = false;
    private bool _estNotificationOuverte = false;
    private string _messageNotification = string.Empty;
    private bool _estNotificationSuccess = true;

    public class ActivityDetectedMessage { }

    [ObservableProperty]
    private string roleUtilisateurConnecte;

    [ObservableProperty]
    private string _etatRobot = "Hors Connexion"; // Actif / Inactif

    [ObservableProperty]
    private string _modeRobot = "---"; // T1 / T2 / AUTO / EXT

    public bool EstConnecte
    {
        get => _estConnecte;
        private set => SetProperty(ref _estConnecte, value);
    }

    public bool EstPopupOuvert
    {
        get => _estPopupOuvert;
        set => SetProperty(ref _estPopupOuvert, value);
    }

    public bool EstNotificationOuverte
    {
        get => _estNotificationOuverte;
        set => SetProperty(ref _estNotificationOuverte, value);
    }

    public string MessageNotification
    {
        get => _messageNotification;
        set => SetProperty(ref _messageNotification, value);
    }

    public bool EstNotificationSuccess
    {
        get => _estNotificationSuccess;
        set => SetProperty(ref _estNotificationSuccess, value);
    }

    public DateTime DateHeureActuelle { get; private set; }

    public int NombrePiecesTraitees
    {
        get => _nombrePiecesTraitees;
        private set => SetProperty(ref _nombrePiecesTraitees, value);
    }

    public double TempsCycle
    {
        get => _tempsCycle;
        private set => SetProperty(ref _tempsCycle, value);
    }

    public int ValeurCadence
    {
        get => _valeurCadence;
        private set => SetProperty(ref _valeurCadence, value);
    }

    public string NomUtilisateur
    {
        get => _nomUtilisateur;
        set
        {
            if (SetProperty(ref _nomUtilisateur, value))
            {
                (CommandeConnexion as RelayCommand)?.NotifyCanExecuteChanged();
            }
        }
    }

    public string MotDePasse
    {
        get => _motDePasse;
        set
        {
            if (SetProperty(ref _motDePasse, value))
            {
                (CommandeConnexion as RelayCommand)?.NotifyCanExecuteChanged();
            }
        }
    }

    public Article ArticleSelectionne
    {
        get => _articleSelectionne;
        set
        {
            if (SetProperty(ref _articleSelectionne, value))
            {
                (CommandeValiderArticle as RelayCommand)?.NotifyCanExecuteChanged();
            }
        }
    }

    public Article ArticleActuel
    {
        get => _articleActuel;
        set => SetProperty(ref _articleActuel, value);
    }

    public ObservableCollection<Article> Articles => _gestionArticlesVM?.Articles;
    public ICommand CommandeConnexion { get; }
    public ICommand CommandeStop { get; }
    public ICommand CommandeReset { get; }
    public ICommand CommandeStart { get; }
    public ICommand CommandeConnexionDeconnexionToggle { get; }
    public ICommand CommandeFermerPopup { get; }
    public ICommand CommandeFermerNotification { get; }
    public ICommand CommandeValiderArticle { get; }

    public accueilViewModel(gestionArticlesViewModel gestionArticlesVM, RobotCommunicationService robotService)
    {
        _gestionArticlesVM = gestionArticlesVM;
        _robotService = robotService;
        DateHeureActuelle = DateTime.Now;

        CommandeConnexion = new RelayCommand(ExecuterConnexion, CanExecuteConnexion);
        CommandeStart = new AsyncRelayCommand(ExecuterStart);
        CommandeStop = new AsyncRelayCommand(ExecuterStop);
        CommandeReset = new RelayCommand(ExecuterReset);
        CommandeConnexionDeconnexionToggle = new RelayCommand(ExecuterConnexionDeconnexionToggle);
        CommandeFermerPopup = new RelayCommand(FermerPopup);
        CommandeFermerNotification = new RelayCommand(FermerNotification);
        CommandeValiderArticle = new RelayCommand(ExecuterValiderArticle, CanExecuteValiderArticle);

        WeakReferenceMessenger.Default.Register<VariableUpdateMessage>(this);
        WeakReferenceMessenger.Default.Register<RobotCommunicationService.RobotConnectionChangeMessage>(this);

        //_ = StartPollingForRobotState();

        _timer = new System.Timers.Timer(1000);
        _timer.Elapsed += (s, e) =>
        {
            DateHeureActuelle = DateTime.Now;
            OnPropertyChanged(nameof(DateHeureActuelle));
        };
        _timer.Start();

        try
        {
            var response = WeakReferenceMessenger.Default.Send<RequestCurrentStateMessage>();

            if (response != null && response.HasReceivedResponse)
            {
                EstConnecte = response.Response.IsConnected;
                RoleUtilisateurConnecte = response.Response.Role;
                if (EstConnecte)
                {
                    NomUtilisateur = string.Empty;
                    MotDePasse = string.Empty;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur de synchronisation de connexion: {ex.Message}");
        }

    }


    private void ExecuterConnexionDeconnexionToggle()
    {
        if (EstConnecte)
        {
            ExecuterDeconnexion();
        }
        else
        {
            OuvrirPopup();
        }
    }

    private void OuvrirPopup()
    {
        EstPopupOuvert = true;
    }

    private void FermerPopup()
    {
        EstPopupOuvert = false;
        if (!EstConnecte)
        {
            NomUtilisateur = string.Empty;
            MotDePasse = string.Empty;
        }
    }

    private void FermerNotification()
    {
        EstNotificationOuverte = false;
    }

    private void AfficherNotification(string message, bool isSuccess)
    {
        MessageNotification = message;
        EstNotificationSuccess = isSuccess;
        EstNotificationOuverte = true;

        var timer = new System.Timers.Timer(2000);
        timer.Elapsed += (s, e) =>
        {
            EstNotificationOuverte = false;
            timer.Stop();
            timer.Dispose();
        };
        timer.Start();
    }

    private void ExecuterConnexion()
    {
        var utilisateurs = _utilisateurService.GetAll();
        var utilisateur = utilisateurs.FirstOrDefault(u =>
            u.Matricule == NomUtilisateur && u.MotDePasse == MotDePasse);

        if (utilisateur != null)
        {
            EstConnecte = true;
            EstPopupOuvert = false;
            RoleUtilisateurConnecte = utilisateur.Role;
            AfficherNotification($"Connexion réussie ! Bienvenue {utilisateur.Nom} ({utilisateur.Role}).", true);

            if (utilisateur.Role == "administrateur")
            {
                if (_adminLogoutTimer != null)
                {
                    _adminLogoutTimer.Stop();
                    _adminLogoutTimer.Dispose();
                }
                _adminLogoutTimer = new System.Timers.Timer(5 * 60 * 1000);
                _adminLogoutTimer.Elapsed += (s, e) =>
                {
                    _adminLogoutTimer.Stop();
                    _adminLogoutTimer.Dispose();
                    _adminLogoutTimer = null;
                    App.Current.Dispatcher.Invoke(() =>
                    {
                        ExecuterDeconnexion();
                        AfficherNotification("Déconnexion automatique de l'administrateur après 5 minutes.", false);
                    });
                };
                _adminLogoutTimer.Start();
            }

            WeakReferenceMessenger.Default.Send(new RoleChangedMessage(utilisateur.Role));
            WeakReferenceMessenger.Default.Send(new ConnexionChangeMessage(true));
        }
        else
        {
            EstConnecte = false;
            RoleUtilisateurConnecte = null;
            AfficherNotification("Échec de connexion. Vérifiez vos identifiants.", false);
        }
    }

    private bool CanExecuteConnexion()
    {
        return !string.IsNullOrWhiteSpace(NomUtilisateur) && !string.IsNullOrWhiteSpace(MotDePasse);
    }

    [RelayCommand]
    private async void ExecuterValiderArticle()
    {
        if (ArticleSelectionne != null)
        {
            ArticleActuel = ArticleSelectionne;
            string numArticleValue = ArticleSelectionne.NumArticle.ToString();
            string QuantityValue = ArticleSelectionne.Quantity.ToString();

            bool successNumArticle = await _robotService.WriteVariableAsync(RobotVariable.NumArticle, numArticleValue);

            bool successQuantity = await _robotService.WriteVariableAsync(RobotVariable.Quantity, QuantityValue);

            if (successNumArticle && successQuantity)
            {
                AfficherNotification($"Article validé : {ArticleSelectionne.Name}. NumArticle et Quantity robot mis à jour.", true);
            }
            else
            {
                // Message d'erreur plus précis
                string failedVar = !successNumArticle ? "NumArticle" : "Quantity";
                AfficherNotification($"Article validé, mais ÉCHEC de l'écriture de '{failedVar}' dans le robot.", false);

                var window = new HMI_kuka.Views.MessageWindow($"ÉCHEC de l'écriture de '{failedVar}' dans le robot.");
                window.ShowDialog();
            }
        }
    }

    private bool CanExecuteValiderArticle()
    {
        return ArticleSelectionne != null;
    }

    /* private async Task ExecuterStop()
     {
         try
         {
             // Envoyer la commande stop au robot
             bool success = await _robotService.WriteVariableAsync(RobotVariable.CommandeStartStop, "FALSE");

             if (!success)
             {
                 AfficherNotification("ÉCHEC de l'envoi de la commande STOP au robot.", false);
                 return;
             }

             // Attendre que le robot soit réellement stoppé
             bool estStoppe = false;
             while (!estStoppe)
             {
                 var result = await _robotService.ReadVariablesAsync(new[] { RobotVariable.EstStopee });
                 if (result.TryGetValue(RobotVariable.EstStopee, out string value) &&
                     value.Equals("true", StringComparison.OrdinalIgnoreCase))
                 {
                     estStoppe = true;
                     break; // Robot stoppé
                 }

                 await Task.Delay(150); // petite pause avant la prochaine lecture
             }

             // Une fois le robot réellement stoppé, appeler StopAndCancelProgram
             await _robotService.StopAndCancelProgram();

             AfficherNotification("Production arrêtée.", true);
         }
         catch (Exception ex)
         {
             AfficherNotification($"Erreur lors de l'arrêt: {ex.Message}", false);
         }
     }*/


    /* private async Task ExecuterStop()
     {
         try
         {
             bool success = await _robotService.WriteVariableAsync(RobotVariable.CommandeStartStop, "FALSE");

             if (success)
             {
                 await _robotService.StopAndCancelProgram(); 
                 AfficherNotification("Production arrêtée.", true);
             }
             else
             {
                 AfficherNotification("ÉCHEC de l'envoi de la commande STOP au robot.", false);
             }
         }
         catch (Exception ex)
         {
             AfficherNotification($"Erreur lors de l'arrêt: {ex.Message}", false);
         }
     }*/

    private async void ExecuterReset()
    {
        var window = new HMI_kuka.Views.ResetConfirmationWindow
        {
            Owner = System.Windows.Application.Current.MainWindow
        };

        window.ShowDialog();

        if (window.UserConfirmed)
        {
            await _robotService.WriteVariableAsync(RobotVariable.NombrePiecesTraitees, "0");
            AfficherNotification("Compteur de pièces réinitialisé.", true);
        }
        else
        {
            AfficherNotification("Reset annulé.", false);
        }
    }

    /*  private async void ExecuterReset()
      {
          //NombrePiecesTraitees = 0;     
          await _robotService.WriteVariableAsync(RobotVariable.NombrePiecesTraitees, "0");
          AfficherNotification("Valeurs réinitialisées.", true);
      }*/

    private void ExecuterDeconnexion()
    {
        EstConnecte = false;
        NomUtilisateur = string.Empty;
        MotDePasse = string.Empty;
        ArticleActuel = null;
        ArticleSelectionne = null;
        RoleUtilisateurConnecte = null;
        if (_adminLogoutTimer != null)
        {
            _adminLogoutTimer.Stop();
            _adminLogoutTimer.Dispose();
            _adminLogoutTimer = null;
        }

        WeakReferenceMessenger.Default.Send(new ConnexionChangeMessage(false));
        WeakReferenceMessenger.Default.Send(new RoleChangedMessage(string.Empty));

        AfficherNotification("Déconnexion réussie.", true);
        _ = ExecuterStop();
    }

    private async Task ExecuterStop()
    {
        try
        {
            if (!await _robotService.WriteVariableAsync(RobotVariable.Stop_robot, "TRUE"))
            {
                AfficherNotification("ÉCHEC de l'envoi de la commande STOP au robot.", false);
                return;
            }

            while (true)
            {
                var result = await _robotService.ReadVariablesAsync(new[] { RobotVariable.EstStopee });
                if (result.TryGetValue(RobotVariable.EstStopee, out string value) &&
                    value.Equals("true", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }
                await Task.Delay(150);
            }

            await _robotService.StopAndCancelProgram();
            AfficherNotification("Production arrêtée.", true);
        }
        catch (Exception ex)
        {
            AfficherNotification($"Erreur lors de l'arrêt: {ex.Message}", false);
        }
        await _robotService.WriteVariableAsync(RobotVariable.Stop_robot, "FALSE");

    }

    private async Task ExecuterStart()
    {
        await _robotService.WriteVariableAsync(RobotVariable.Stop_robot, "FALSE");
        if (ArticleActuel == null)
        {
            AfficherNotification("Veuillez d’abord sélectionner un article.", false);
            return;
        }

        using var cts = new CancellationTokenSource();
        CancellationToken token = cts.Token;

        const string programmeKuka = "moduleauto";

        try
        {
            await _robotService.WriteVariableAsync(RobotVariable.Stop_robot, "FALSE");
            TaskState resultat = await _robotService.StartTask(programmeKuka, token);

            if (resultat == TaskState.Completed)
                AfficherNotification("Prog s'arrête", true);
            else
                AfficherNotification("Le programme robot s’est terminé en erreur.", false);
        }
        catch (OperationCanceledException)
        {
            AfficherNotification("Démarrage annulé (timeout ou arrêt manuel).", false);
        }
        catch (Exception ex)
        {
            AfficherNotification($"Erreur démarrage : {ex.Message}", false);
        }
    }


    public void Receive(RobotCommunicationService.RobotConnectionChangeMessage message)
    {
        // Gérer les changements de connexion robot si nécessaire
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            if (!message.Value) // Si déconnecté
            {
                EtatRobot = "Hors Connexion";
                ModeRobot = "---";
            }
        });
    }

    public void Receive(VariableUpdateMessage message)
    {
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            switch (message.Variable)
            {
                case RobotVariable.EtatRobot:
                    string rawValue = message.Value.Value?.Trim() ?? "null";
                    Console.WriteLine($"ÉtatRobot - Valeur brute reçue: '{rawValue}' (Type: {rawValue?.GetType().Name})");

                    if (int.TryParse(rawValue, out int etatValue))
                    {
                        EtatRobot = etatValue == 1 ? "Actif" : "Inactif";
                        Console.WriteLine($"ÉtatRobot - Conversion réussie: {etatValue} -> {EtatRobot}");
                    }
                    else
                    {
                        // Essayer d'autres formats
                        if (bool.TryParse(rawValue, out bool boolValue))
                        {
                            EtatRobot = boolValue ? "Actif" : "Inactif";
                            Console.WriteLine($"ÉtatRobot - Conversion booléenne réussie: {boolValue} -> {EtatRobot}");
                        }
                        else if (rawValue?.ToUpper() == "TRUE")
                        {
                            EtatRobot = "Actif";
                            Console.WriteLine($"ÉtatRobot - Format 'TRUE' détecté -> {EtatRobot}");
                        }
                        else if (rawValue?.ToUpper() == "FALSE")
                        {
                            EtatRobot = "Inactif";
                            Console.WriteLine($"ÉtatRobot - Format 'FALSE' détecté -> {EtatRobot}");
                        }
                        else
                        {
                            EtatRobot = $"Erreur Lecture: '{rawValue}'";
                            Console.WriteLine($"ÉtatRobot - Aucun format reconnu: '{rawValue}'");
                        }
                    }
                    break;

                case RobotVariable.ModeAUTO:
                    if ((message.Value.Value?.Trim().ToUpper() ?? "FALSE") == "TRUE")
                    {
                        ModeRobot = "AUTO";
                    }
                    // Ne pas réinitialiser si d'autres modes sont actifs
                    else if (ModeRobot == "AUTO")
                    {
                        ModeRobot = "---";
                    }
                    break;

                case RobotVariable.ModeEXT:
                    if ((message.Value.Value?.Trim().ToUpper() ?? "FALSE") == "TRUE")
                    {
                        ModeRobot = "EXT";
                    }
                    else if (ModeRobot == "EXT")
                    {
                        ModeRobot = "---";
                    }
                    break;

                case RobotVariable.ModeT1:
                    if ((message.Value.Value?.Trim().ToUpper() ?? "FALSE") == "TRUE")
                    {
                        ModeRobot = "T1";
                    }
                    else if (ModeRobot == "T1")
                    {
                        ModeRobot = "---";
                    }
                    break;

                case RobotVariable.ModeT2:
                    if ((message.Value.Value?.Trim().ToUpper() ?? "FALSE") == "TRUE")
                    {
                        ModeRobot = "T2";
                    }
                    else if (ModeRobot == "T2")
                    {
                        ModeRobot = "---";
                    }
                    break;

                case RobotVariable.NombrePiecesTraitees:
                    if (int.TryParse(message.Value.Value, out int pieces))
                        NombrePiecesTraitees = pieces;
                    break;

                case RobotVariable.TempsCycle:
                    // S'assurer que le format décimal est correctement lu (point ou virgule)
                    if (double.TryParse(
                            message.Value.Value,
                            System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture,
                            out double cycleTime))
                    {
                        TempsCycle = Math.Round(cycleTime, 2);
                    }
                    break;

                case RobotVariable.ValeurCadence:
                    if (int.TryParse(message.Value.Value, out int cadence))
                        ValeurCadence = cadence;
                    break;

            }

            Console.WriteLine($"Variable {message.Variable} mise à jour: {message.Value.Value} -> État: {EtatRobot}, Mode: {ModeRobot}");
        });
    }

    public class ConnexionChangeMessage
    {
        public bool EstConnecte { get; }
        public ConnexionChangeMessage(bool estConnecte) => EstConnecte = estConnecte;
    }
    public class RoleChangedMessage
    {
        public string Role { get; }
        public RoleChangedMessage(string role) => Role = role;
    }
    public class RequestCurrentStateMessage : RequestMessage<CurrentStateResponse> { }
    public class CurrentStateResponse
    {
        public bool IsConnected { get; }
        public string Role { get; }
        public CurrentStateResponse(bool isConnected, string role) { IsConnected = isConnected; Role = role; }
    }

    public void Dispose()
    {
        _timer?.Dispose();
        _adminLogoutTimer?.Dispose();

        CommunityToolkit.Mvvm.Messaging.WeakReferenceMessenger.Default.UnregisterAll(this);

    }
}