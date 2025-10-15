using CommunityToolkit.Mvvm.ComponentModel;
using HMI_kuka.Services;
using System.Collections.ObjectModel;
using System.Linq;
using HMI_kuka.Models;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;

namespace HMI_kuka.ViewModels
{
    public partial class AlarmesViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Alarme> alarmes;

        private List<Alarme> _allAlarmes = new List<Alarme>();

        [ObservableProperty]
        private AlarmeDataService _dataService = new AlarmeDataService();

        [ObservableProperty]
        private DateTime? selectedDate = null;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanGoToPreviousPage))]
        [NotifyPropertyChangedFor(nameof(CanGoToNextPage))]
        private int currentPage = 1;

        [ObservableProperty]
        private int pageSize = 12;

        [ObservableProperty]
        private int totalPages = 1;

        [ObservableProperty]
        private Alarme alarmeSelectionnee;

        [ObservableProperty]
        private bool detailsVisible = false;

        public IRelayCommand GoToPreviousPageCommand { get; }
        public IRelayCommand GoToNextPageCommand { get; }
        public IRelayCommand ApplyFilterCommand { get; }
        public IRelayCommand ClearFilterCommand { get; }
        public IRelayCommand ShowDetailsCommand { get; }
        public IRelayCommand HideDetailsCommand { get; }

        public bool CanGoToPreviousPage => CurrentPage > 1;
        public bool CanGoToNextPage => CurrentPage < TotalPages;

        public AlarmesViewModel()
        {
            // Initialisation des commandes
            GoToPreviousPageCommand = new RelayCommand(GoToPreviousPage, () => CanGoToPreviousPage);
            GoToNextPageCommand = new RelayCommand(GoToNextPage, () => CanGoToNextPage);
            ApplyFilterCommand = new RelayCommand(ApplyFilter);
            ClearFilterCommand = new RelayCommand(ClearFilter);
            ShowDetailsCommand = new RelayCommand(ShowDetails);
            HideDetailsCommand = new RelayCommand(HideDetails);

            // Chargement initial
            LoadAllAlarmes();
            LoadPage();

            WeakReferenceMessenger.Default.Register<NewAlarmeAddedMessage>(this, (r, m) =>
            {
                LoadAllAlarmes();
                LoadPage();
            });

            WeakReferenceMessenger.Default.Register<DefautDetectionMessage>(this, (r, m) =>
            {
                Console.WriteLine($"Défaut reçu: {m.CodeDefaut} - {m.Description}");
            });

            // S'abonner au message de reset du badge
            WeakReferenceMessenger.Default.Register<ResetAlarmeBadgeMessage>(this, (r, m) =>
            {
                // Le badge est géré par ShellViewModel, on peut reset ici si nécessaire
            });
        }


        private void ApplyFilter()
        {
            CurrentPage = 1;
            LoadAllAlarmes();
            LoadPage();
        }

        private void ClearFilter()
        {
            SelectedDate = null;
            ApplyFilter();
        }

        private void ShowDetails()
        {
            if (AlarmeSelectionnee != null)
            {
                DetailsVisible = true;
            }
        }

        private void HideDetails()
        {
            DetailsVisible = false;
            AlarmeSelectionnee = null;
        }

        partial void OnAlarmeSelectionneeChanged(Alarme value)
        {
            if (value != null)
            {
                DetailsVisible = true;
            }
        }

        private void LoadAllAlarmes()
        {
            var allData = _dataService.GetAll();

            if (SelectedDate.HasValue)
            {
                DateTime startOfDay = SelectedDate.Value.Date;
                DateTime endOfDay = SelectedDate.Value.Date.AddDays(1).AddSeconds(-1);

                _allAlarmes = allData
                                .Where(a => a.Temps >= startOfDay && a.Temps <= endOfDay)
                                .OrderByDescending(a => a.Temps)
                                .ToList();
            }
            else
            {
                _allAlarmes = allData
                                .OrderByDescending(a => a.Temps)
                                .ToList();
            }

            TotalPages = (int)Math.Ceiling((double)_allAlarmes.Count / PageSize);

            if (CurrentPage > TotalPages)
            {
                CurrentPage = TotalPages > 0 ? TotalPages : 1;
            }
            if (TotalPages == 0) TotalPages = 1;

            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                GoToPreviousPageCommand.NotifyCanExecuteChanged();
                GoToNextPageCommand.NotifyCanExecuteChanged();
            });
        }

        private void LoadPage()
        {
            int skip = (CurrentPage - 1) * PageSize;

            var pageAlarmes = _allAlarmes
                                .Skip(skip)
                                .Take(PageSize)
                                .ToList();

            Alarmes = new ObservableCollection<Alarme>(pageAlarmes);

            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                GoToPreviousPageCommand.NotifyCanExecuteChanged();
                GoToNextPageCommand.NotifyCanExecuteChanged();
            });
        }

        private void GoToPreviousPage()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
            }
        }

        private void GoToNextPage()
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
            }
        }

        partial void OnCurrentPageChanged(int oldValue, int newValue)
        {
            LoadPage();
        }
    }

    public class NewAlarmeAddedMessage { }

}