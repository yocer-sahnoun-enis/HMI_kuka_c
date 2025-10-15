using System.Windows.Controls;
using HMI_kuka.ViewModels;

namespace HMI_kuka.Views;

public partial class UnitesPage : Page
{
    public UnitesPage(UnitesViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}