using System.Windows.Controls;

using HMI_kuka.ViewModels;

namespace HMI_kuka.Views;

public partial class AlarmesPage : Page
{
    public AlarmesPage(AlarmesViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {

    }
}
