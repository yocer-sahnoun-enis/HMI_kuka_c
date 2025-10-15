using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HMI_kuka.Contracts.Services;
using HMI_kuka.ViewModels;
using System.Windows.Input;

namespace HMI_kuka.ViewModels;

public class QRcodeViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;
    public ICommand GoBackCommand { get; }

    public QRcodeViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;

        GoBackCommand = new RelayCommand(ExecuteGoBack);
    }

    private void ExecuteGoBack()
    {
        if (_navigationService.CanGoBack)
        {
            _navigationService.GoBack();
        }
        else
        {
            _navigationService.NavigateTo(typeof(accueilViewModel).FullName);
        }
    }
}