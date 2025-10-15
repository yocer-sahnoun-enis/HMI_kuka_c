using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using HMI_kuka.ViewModels;
using HMI_kuka.Models;

namespace HMI_kuka.Views;

public partial class gestionArticlesPage : Page
{
    private gestionArticlesViewModel _viewModel;

    public gestionArticlesPage(gestionArticlesViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        _viewModel = viewModel;

       ArticlesDataGrid.ItemsSource = _viewModel.Articles;

        ArticlesDataGrid.SelectionChanged += (s, e) =>
        {
            _viewModel.SelectedArticle = ArticlesDataGrid.SelectedItem as Article;
        };

        ArticleIdTextBox.SetBinding(TextBox.TextProperty, new Binding("Id")
        {
            Source = _viewModel,
            Mode = BindingMode.OneWay
        });

        ArticleNameTextBox.SetBinding(TextBox.TextProperty, new Binding("Name")
        {
            Source = _viewModel,
            Mode = BindingMode.TwoWay,
            UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
        });

        ArticleQuantityTextBox.SetBinding(TextBox.TextProperty, new Binding("Quantity")
        {
            Source = _viewModel,
            Mode = BindingMode.TwoWay,
            Converter = new IntToStringConverter(),
            UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
        });

        ArticleDatePicker.SetBinding(DatePicker.SelectedDateProperty, new Binding("DateModification")
        {
            Source = _viewModel,
            Mode = BindingMode.OneWay 
        });
    }
}

public class IntToStringConverter : IValueConverter
{
    public object Convert(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        return value?.ToString() ?? "0";
    }

    public object ConvertBack(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        if (int.TryParse(value as string, out int result))
        {
            return result;
        }
        return 0;
    }
}