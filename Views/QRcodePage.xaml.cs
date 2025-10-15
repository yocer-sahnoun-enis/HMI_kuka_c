using CommunityToolkit.Mvvm.Input;
using HMI_kuka.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace HMI_kuka.Views;

public partial class QRcodePage : Page
{
    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is QRcodeViewModel viewModel)
        {
            if (viewModel.GoBackCommand is IRelayCommand command && command.CanExecute(null))
            {
                command.Execute(null);
            }
          }
    }

    public QRcodePage(QRcodeViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}