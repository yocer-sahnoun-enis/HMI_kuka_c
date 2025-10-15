using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using HMI_kuka.Contracts.Services;
using HMI_kuka.Properties;
using HMI_kuka.ViewModels;
using HMI_kuka.Views;
using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using static HMI_kuka.ViewModels.accueilViewModel;

namespace HMI_kuka.ViewModels
{
    public partial class ShellViewModel : ObservableObject,
        IRecipient<ConnexionChangeMessage>,
        IRecipient<RoleChangedMessage>,
        IRecipient<RequestCurrentStateMessage>,
        IRecipient<NavigateToAlarmesMessage>,
        IRecipient<DefautDetectionMessage>
    {
        private readonly INavigationService _navigationService;
        private HamburgerMenuItem _selectedMenuItem;
        private RelayCommand _goBackCommand;
        private ICommand _menuItemInvokedCommand;
        private ICommand _loadedCommand;
        private ICommand _unloadedCommand;

        private readonly List<HamburgerMenuItem> _allMenuItems;

        [ObservableProperty]
        private int _nombreNouvellesAlarmes = 0;

        [ObservableProperty]
        private string _badgeAlarmes = string.Empty;

        [ObservableProperty]
        private bool _showAlarmeBadge = false;

        public ObservableCollection<HamburgerMenuItem> MenuItems { get; } = new ObservableCollection<HamburgerMenuItem>();

        public HamburgerMenuItem SelectedMenuItem
        {
            get { return _selectedMenuItem; }
            set { SetProperty(ref _selectedMenuItem, value); }
        }

        private bool _estConnecte = false;
        public bool EstConnecte
        {
            get => _estConnecte;
            set
            {
                if (SetProperty(ref _estConnecte, value))
                {
                    UpdateMenuItems();
                }
            }
        }

        private string _roleUtilisateurConnecte = string.Empty;
        public string RoleUtilisateurConnecte
        {
            get => _roleUtilisateurConnecte;
            set
            {
                if (SetProperty(ref _roleUtilisateurConnecte, value))
                {
                    UpdateMenuItems();
                }
            }
        }

        public ICommand LoadedCommand => _loadedCommand ??= new RelayCommand(OnLoaded);
        public ICommand UnloadedCommand => _unloadedCommand ??= new RelayCommand(OnUnloaded);
        public ICommand MenuItemInvokedCommand => _menuItemInvokedCommand ??= new RelayCommand(OnMenuItemInvoked);
        public RelayCommand GoBackCommand => _goBackCommand ??= new RelayCommand(OnGoBack, CanGoBack);

        private RelayCommand _shutdownCommand;
        public RelayCommand ShutdownCommand =>
            _shutdownCommand ??= new RelayCommand(ConfirmShutdown);

        private void ConfirmShutdown()
        {
            var win = new ShutdownConfirmationWindow
            {
                Owner = System.Windows.Application.Current.MainWindow
            };

            win.ShowDialog();

            if (win.UserConfirmed)
                System.Windows.Application.Current.Shutdown();
        }

        public ShellViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
            _allMenuItems = new List<HamburgerMenuItem>()

            {
                new HamburgerMenuGlyphItem() { Label = "Page Principal", Glyph = "\uE10F", TargetPageType = typeof(accueilViewModel), Tag = "Public" },
                new HamburgerMenuGlyphItem() { Label = "Details", Glyph = "\uE8EA", TargetPageType = typeof(QRcodeViewModel), Tag = "Public" },
                new HamburgerMenuGlyphItem() { Label = "Historique des Alarmes", Glyph = "\uE9CE", TargetPageType = typeof(AlarmesViewModel), Tag = "Public" },
                new HamburgerMenuGlyphItem() { Label = "Unités de Production", Glyph = "\uE81E", TargetPageType = typeof(UnitesViewModel), Tag = "Private" },
                new HamburgerMenuGlyphItem() { Label = "Gestion des Articles", Glyph = "\uE8F1", TargetPageType = typeof(gestionArticlesViewModel), Tag = "Private" },
                new HamburgerMenuGlyphItem() {  Label = "Gestion des Utilisateurs", Glyph = "\uE716", TargetPageType = typeof(gestionUtilisateursViewModel), Tag = "Private", ToolTip = "AdminOnly" },

                 new HamburgerMenuGlyphItem{Label = "Arrêter l'application",Glyph = "\xE7E8",Tag   = "Shutdown", TargetPageType = null, Command=ShutdownCommand }
            };

            UpdateMenuItems();
            WeakReferenceMessenger.Default.Register<ConnexionChangeMessage>(this);
            WeakReferenceMessenger.Default.Register<RoleChangedMessage>(this);
            WeakReferenceMessenger.Default.Register<RequestCurrentStateMessage>(this);
            WeakReferenceMessenger.Default.Register<NavigateToAlarmesMessage>(this);
            WeakReferenceMessenger.Default.Register<DefautDetectionMessage>(this);
            WeakReferenceMessenger.Default.Register<ResetAlarmeBadgeMessage>(this, (r, m) => ResetAlarmeBadge());
        }

        public void Receive(NavigateToAlarmesMessage message)
        {
            var alarmesItem = _allMenuItems.First(i => i.TargetPageType == typeof(AlarmesViewModel));
            if (alarmesItem != null)
            {
                SelectedMenuItem = alarmesItem; 
                NavigateTo(typeof(AlarmesViewModel));
            }
        }

        public void Receive(ConnexionChangeMessage message)
        {
            EstConnecte = message.EstConnecte;
        }

        public void Receive(RoleChangedMessage message)
        {
            RoleUtilisateurConnecte = message.Role;
        }

        public void Receive(RequestCurrentStateMessage message)
        {
            message.Reply(new CurrentStateResponse(EstConnecte, RoleUtilisateurConnecte));
        }

        public void Receive(DefautDetectionMessage message)
        {
            Console.WriteLine($"Message DefautDetectionMessage reçu:");
            Console.WriteLine($"   - SystemId: {message.SystemId}");
            Console.WriteLine($"   - Colonne: {message.Colonne}");
            Console.WriteLine($"   - Code: {message.CodeDefaut}");
            Console.WriteLine($"   - Source: {message.Source}");

            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                // 1. Incrémenter le badge
                NombreNouvellesAlarmes++;
                BadgeAlarmes = NombreNouvellesAlarmes > 0 ? NombreNouvellesAlarmes.ToString() : "";
                ShowAlarmeBadge = NombreNouvellesAlarmes > 0;

                Console.WriteLine($"Badge mis à jour: {NombreNouvellesAlarmes}");

                // 2. Afficher la notification
                Console.WriteLine($"Tentative d'affichage de la fenêtre...");
                ShowToastNotification(message);
            });
        }

        private void ShowDefautNotification(DefautDetectionMessage message)
        {
            // Style identique à NotifyConnectionLost
            var window = new HMI_kuka.Views.MessageWindow(
                $"DÉFAUT SYSTÈME DÉTECTÉ\n\n" +
                $"• Source: {message.Source}\n" +
                $"• Problème: {message.CodeDefaut}\n" +
                $"• Description: {message.Description}\n" +
                //$"• Position: Système {message.SystemId}, Colonne {message.Colonne}\n\n" +
                $"Action: Consulter l'historique des alarmes pour plus de détails.");
            window.ShowDialog();
        }

        private void ShowToastNotification(DefautDetectionMessage message)
        {
            try
            {
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    ShowDefautNotification(message);
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur notification défaut: {ex.Message}");
            }
        }
        private void ResetAlarmeBadge()
        {
            NombreNouvellesAlarmes = 0;
            BadgeAlarmes = "";
            ShowAlarmeBadge = false;
        }

        private void UpdateMenuItems()
        {
            MenuItems.Clear();

            // Ajouter TOUS les items Public
            var publicItems = _allMenuItems.Where(i => (string)i.Tag == "Public");
            foreach (var item in publicItems)
            {
                MenuItems.Add(item);
            }

            // Filtrage des pages privées - seulement si connecté
            if (EstConnecte)
            {
                var privateItems = _allMenuItems.Where(i => (string)i.Tag == "Private");

                foreach (var item in privateItems)
                {
                    bool isAdminOnly = (item.ToolTip as string) == "AdminOnly";

                    if (!isAdminOnly || (isAdminOnly && RoleUtilisateurConnecte == "administrateur"))
                    {
                        MenuItems.Add(item);
                    }
                }
            }
            var shutdown = _allMenuItems.First(i => (string)i.Tag == "Shutdown");
            MenuItems.Add(shutdown);

            // Gestion de la sélection d'item
            if (SelectedMenuItem != null)
            {
                var currentItem = _allMenuItems.FirstOrDefault(i => i.TargetPageType == SelectedMenuItem.TargetPageType);

                if (currentItem != null && !MenuItems.Contains(currentItem))
                {
                    // Retourner à l'accueil si l'item courant n'est plus accessible
                    var accueilItem = _allMenuItems.First(i => i.TargetPageType == typeof(accueilViewModel));
                    NavigateTo(accueilItem.TargetPageType);
                    SelectedMenuItem = accueilItem;
                }
            }

            if (SelectedMenuItem == null || !MenuItems.Contains(SelectedMenuItem))
            {
                SelectedMenuItem = MenuItems.FirstOrDefault();
            }
        }

        private void OnNavigated(object sender, string viewModelName)
        {
            var item = _allMenuItems
                        .OfType<HamburgerMenuItem>()
                        .FirstOrDefault(i => viewModelName == i.TargetPageType?.FullName);
            if (item != null)
            {
                SelectedMenuItem = item;
            }

            GoBackCommand.NotifyCanExecuteChanged();
        }

        private void OnLoaded()
        {
            _navigationService.Navigated += OnNavigated;
        }

        private void OnUnloaded()
        {
            _navigationService.Navigated -= OnNavigated;
            //WeakReferenceMessenger.Default.UnregisterAll(this);
        }

        private bool CanGoBack()
            => _navigationService.CanGoBack;

        private void OnGoBack()
            => _navigationService.GoBack();

        private void OnMenuItemInvoked()
        {
            if (SelectedMenuItem?.TargetPageType == typeof(AlarmesViewModel))
            {
                ResetAlarmeBadge();
            }
            NavigateTo(SelectedMenuItem.TargetPageType);
        }

        private void NavigateTo(Type targetViewModel)
        {
            if (targetViewModel != null)
            {
                _navigationService.NavigateTo(targetViewModel.FullName);
            }
        }
    }

    // Messages
    public class NavigateToAlarmesMessage { }
    public class ResetAlarmeBadgeMessage { }

}