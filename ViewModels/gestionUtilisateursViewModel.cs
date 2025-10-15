using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Input;
using HMI_kuka.Services;
using HMI_kuka.Models;

namespace HMI_kuka.ViewModels;

public partial class gestionUtilisateursViewModel : ObservableObject
{
    private int _id;
    private string _matricule = string.Empty;
    private string _nom = string.Empty;
    private string _prenom = string.Empty;
    private string _role = string.Empty;
    private string _motDePasse = string.Empty;
    private Utilisateur _utilisateurSelectionne;
    private readonly UtilisateurDataService _service = new UtilisateurDataService();


    [ObservableProperty]
    private string _motDePasseTemporaire = string.Empty;

    [ObservableProperty]
    private string _confirmationMotDePasse = string.Empty;

    [ObservableProperty]
    private string _messageErreur = string.Empty;

    public int Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    public string Matricule
    {
        get => _matricule;
        set => SetProperty(ref _matricule, value);
    }

    public string Nom
    {
        get => _nom;
        set => SetProperty(ref _nom, value);
    }

    public string Prenom
    {
        get => _prenom;
        set => SetProperty(ref _prenom, value);
    }

    public string Role
    {
        get => _role;
        set => SetProperty(ref _role, value);
    }

    public string MotDePasse
    {
        get => _motDePasse;
        set => SetProperty(ref _motDePasse, value);
    }

    public Utilisateur UtilisateurSelectionne
    {
        get => _utilisateurSelectionne;
        set
        {
            if (SetProperty(ref _utilisateurSelectionne, value))
            {
                if (value != null)
                {
                    Id = value.Id;
                    Matricule = value.Matricule;
                    Nom = value.Nom;
                    Prenom = value.Prenom;
                    Role = value.Role;
                    MotDePasseTemporaire = value.MotDePasse; 
                    ConfirmationMotDePasse = value.MotDePasse; 
                }
                else
                {
                    ClearFields();
                }
                ((RelayCommand)ModifierUtilisateurCommand).NotifyCanExecuteChanged();
                ((RelayCommand)SupprimerUtilisateurCommand).NotifyCanExecuteChanged();
            }
        }
    }
    public ObservableCollection<Utilisateur> Utilisateurs { get; } = new ObservableCollection<Utilisateur>();
    public ObservableCollection<string> Roles { get; } = new ObservableCollection<string>
    {
        "administrateur",
        "operateur"
    };

    public ICommand AjouterUtilisateurCommand { get; }
    public ICommand ModifierUtilisateurCommand { get; }
    public ICommand SupprimerUtilisateurCommand { get; }

    public gestionUtilisateursViewModel()
    {
        AjouterUtilisateurCommand = new RelayCommand(ExecuteAjouterUtilisateur);
        ModifierUtilisateurCommand = new RelayCommand(ExecuteModifierUtilisateur, CanExecuteModifierUtilisateur);
        SupprimerUtilisateurCommand = new RelayCommand(ExecuteSupprimerUtilisateur, CanExecuteSupprimerUtilisateur);

        foreach (var user in _service.GetAll())
            Utilisateurs.Add(user);
    }

    private void ExecuteAjouterUtilisateur()
    {
        if (!string.IsNullOrWhiteSpace(Matricule) && !string.IsNullOrWhiteSpace(Nom) && !string.IsNullOrWhiteSpace(Prenom) && !string.IsNullOrWhiteSpace(Role))
        {
            var newUser = new Utilisateur
            {
                Matricule = Matricule,
                Nom = Nom,
                Prenom = Prenom,
                Role = Role,
                MotDePasse = MotDePasse
            };
            _service.Add(newUser);
            Utilisateurs.Clear();
            foreach (var user in _service.GetAll())
                Utilisateurs.Add(user);
            ClearFields();
        }
    }

    private void ExecuteModifierUtilisateur()
    {
        if (UtilisateurSelectionne != null && !string.IsNullOrWhiteSpace(Matricule) &&
            !string.IsNullOrWhiteSpace(Nom) && !string.IsNullOrWhiteSpace(Prenom) &&
            !string.IsNullOrWhiteSpace(Role))
        {
            if (MotDePasseTemporaire != ConfirmationMotDePasse)
            {
                return;
            }

            UtilisateurSelectionne.Matricule = Matricule;
            UtilisateurSelectionne.Nom = Nom;
            UtilisateurSelectionne.Prenom = Prenom;
            UtilisateurSelectionne.Role = Role;
            UtilisateurSelectionne.MotDePasse = MotDePasseTemporaire;
            _service.Update(UtilisateurSelectionne);

            var utilisateurs = Utilisateurs.ToList();
            Utilisateurs.Clear();
            foreach (var user in utilisateurs)
                Utilisateurs.Add(user);
        }
    }

    private void ExecuteSupprimerUtilisateur()
    {
        if (UtilisateurSelectionne != null)
        {
            _service.Delete(UtilisateurSelectionne.Id);
            Utilisateurs.Clear();
            foreach (var user in _service.GetAll())
                Utilisateurs.Add(user);
            ClearFields();
        }
    }

    private bool CanExecuteModifierUtilisateur() => UtilisateurSelectionne != null;
    private bool CanExecuteSupprimerUtilisateur() => UtilisateurSelectionne != null;

    private void ClearFields()
    {
        Id = 0;
        Matricule = string.Empty;
        Nom = string.Empty;
        Prenom = string.Empty;
        Role = string.Empty;
        MotDePasseTemporaire = string.Empty;
        ConfirmationMotDePasse = string.Empty;
        UtilisateurSelectionne = null;
    }

}
