using System.Windows.Controls;

using HMI_kuka.Contracts.Views;
using HMI_kuka.ViewModels;

using MahApps.Metro.Controls;

namespace HMI_kuka.Views;

public partial class ShellWindow : MetroWindow, IShellWindow
{
    public ShellWindow(ShellViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    public Frame GetNavigationFrame()
        => shellFrame;

    public void ShowWindow()
        => Show();

    public void CloseWindow()
        => Close();


}