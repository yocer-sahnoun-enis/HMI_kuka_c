using HMI_kuka.Converters;
using HMI_kuka.ViewModels;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace HMI_kuka.Views;

public partial class acceuilPage : Page
{
    public acceuilPage(accueilViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        viewModel.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(accueilViewModel.EstConnecte))
            {
                UpdateUI();
            }
        };

        UpdateUI();
    }

    private void UpdateUI()
    {
        var viewModel = DataContext as accueilViewModel;
        if (viewModel != null)
        {
            if (viewModel.EstConnecte)
            {
                PanneauControles.Visibility = Visibility.Visible;
            }
            else
            {
                PanneauControles.Visibility = Visibility.Collapsed;
            }
        }
    }

    private void MotDePassePasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is accueilViewModel viewModel)
        {
            viewModel.MotDePasse = ((PasswordBox)sender).Password;
        }
    }
}

public class BooleanToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        return (value is bool && (bool)value) ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class InverseBooleanConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        return value is bool b ? !b : value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        return value is bool b ? !b : value;
    }
}

public class BooleanToConnexionConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        // Texte "Déconnexion" si connecté, "Se connecter" si déconnecté
        return (value is bool && (bool)value) ? "Déconnexion" : "Se connecter";
    }

    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class BooleanToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter,
                          System.Globalization.CultureInfo culture)
    {
        return (value is bool b && b)
            ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F44336"))
            : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4CAF50"));
    }

    public object ConvertBack(object value, Type targetType, object parameter,
                              System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class BooleanToNotificationStyleConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        if (value is bool && (bool)value)
        {
            return Application.Current.Resources["NotificationSuccessStyle"];
        }
        else
        {
            return Application.Current.Resources["NotificationErrorStyle"];
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class RobotModeToEnableConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string modeRobot)
        {
            // Nous activons (True) SI le mode n'est PAS "AUTO".
            // Si ModeRobot est "AUTO", modeRobot.Equals(...) est True, donc !True = False (désactivé).
            return !modeRobot.Equals("AUTO", StringComparison.OrdinalIgnoreCase);
        }

        // Sécurité : désactiver si la valeur est inconnue.
        return false;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class RobotModeToStartButtonEnableConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string modeRobot)
        {
            // Activer le bouton Start seulement en mode AUTO
            return modeRobot.Equals("AUTO", StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}