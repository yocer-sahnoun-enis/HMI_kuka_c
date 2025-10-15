using HMI_kuka.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace HMI_kuka.Views;

public partial class gestionUtilisateursPage : Page
{
    private gestionUtilisateursViewModel ViewModel => (gestionUtilisateursViewModel)DataContext;

    public gestionUtilisateursPage(gestionUtilisateursViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.PropertyChanged += ViewModel_PropertyChanged;
    }

    private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(gestionUtilisateursViewModel.UtilisateurSelectionne))
        {
            if (ViewModel.UtilisateurSelectionne != null)
            {
                var mdp = ViewModel.UtilisateurSelectionne.MotDePasse ?? string.Empty;
                PasswordBoxMotDePasse.Password = mdp;
                TextBoxMotDePasse.Text = mdp;
                ViewModel.MotDePasseTemporaire = mdp;

                PasswordBoxConfirmation.Password = mdp;
                TextBoxConfirmation.Text = mdp;
                ViewModel.ConfirmationMotDePasse = mdp;
            }
            else
            {
                PasswordBoxMotDePasse.Password = string.Empty;
                TextBoxMotDePasse.Text = string.Empty;
                ViewModel.MotDePasseTemporaire = string.Empty;

                PasswordBoxConfirmation.Password = string.Empty;
                TextBoxConfirmation.Text = string.Empty;
                ViewModel.ConfirmationMotDePasse = string.Empty;
            }
        }
    }

    private void ToggleMotDePasseVisibility(object sender, RoutedEventArgs e)
    {
        TogglePasswordVisibility(PasswordBoxMotDePasse, TextBoxMotDePasse, (Button)sender);

        // Synchroniser avec le ViewModel après le toggle
        if (TextBoxMotDePasse.Visibility == Visibility.Visible)
        {
            ViewModel.MotDePasseTemporaire = TextBoxMotDePasse.Text;
        }
        else
        {
            ViewModel.MotDePasseTemporaire = PasswordBoxMotDePasse.Password;
        }
    }

    private void ToggleConfirmationVisibility(object sender, RoutedEventArgs e)
    {
        TogglePasswordVisibility(PasswordBoxConfirmation, TextBoxConfirmation, (Button)sender);

        // Synchroniser avec le ViewModel après le toggle
        if (TextBoxConfirmation.Visibility == Visibility.Visible)
        {
            ViewModel.ConfirmationMotDePasse = TextBoxConfirmation.Text;
        }
        else
        {
            ViewModel.ConfirmationMotDePasse = PasswordBoxConfirmation.Password;
        }
    }

    private void TogglePasswordVisibility(PasswordBox passwordBox, TextBox textBox, Button button)
    {
        if (passwordBox.Visibility == Visibility.Visible)
        {
            textBox.Text = passwordBox.Password;
            textBox.Visibility = Visibility.Visible;
            passwordBox.Visibility = Visibility.Collapsed;
            button.Content = "🙈";
        }
        else
        {
            passwordBox.Password = textBox.Text;
            passwordBox.Visibility = Visibility.Visible;
            textBox.Visibility = Visibility.Collapsed;
            button.Content = "👁";
        }
    }
    private void PasswordBoxMotDePasse_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (ViewModel != null)
        {
            ViewModel.MotDePasseTemporaire = PasswordBoxMotDePasse.Password;
            TextBoxMotDePasse.Text = PasswordBoxMotDePasse.Password;
        }
    }
    private void TextBoxMotDePasse_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (ViewModel != null)
        {
            ViewModel.MotDePasseTemporaire = TextBoxMotDePasse.Text;
            PasswordBoxMotDePasse.Password = TextBoxMotDePasse.Text;
        }
    }
    private void PasswordBoxConfirmation_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (ViewModel != null)
        {
            ViewModel.ConfirmationMotDePasse = PasswordBoxConfirmation.Password;
            TextBoxConfirmation.Text = PasswordBoxConfirmation.Password;
        }
    }

    private void TextBoxConfirmation_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (ViewModel != null)
        {
            ViewModel.ConfirmationMotDePasse = TextBoxConfirmation.Text;
            PasswordBoxConfirmation.Password = TextBoxConfirmation.Text;
        }
    }



}