using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using System.Windows.Input;
using HMI_kuka.Models;
using HMI_kuka.Services;

namespace HMI_kuka.ViewModels;

public partial class gestionArticlesViewModel : ObservableObject
{
    private int _id;
    private string _name = string.Empty;
    private int _quantity;
    private DateTime _dateModification = DateTime.Now;
    private Article _selectedArticle;
    private string _searchText = string.Empty;
    private string _numArticle = string.Empty;

    private readonly ArticleDataService _dataService = new ArticleDataService();

    public int Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public int Quantity
    {
        get => _quantity;
        set => SetProperty(ref _quantity, value);
    }

    public DateTime DateModification
    {
        get => _dateModification;
        set => SetProperty(ref _dateModification, value);
    }
    public string NumArticle
    {
        get => _numArticle;
        set => SetProperty(ref _numArticle, value);
    }
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                ArticlesView.Refresh();
            }
        }
    }

    public Article SelectedArticle
    {
        get => _selectedArticle;
        set
        {
            if (SetProperty(ref _selectedArticle, value))
            {
                if (value != null)
                {
                    Id = value.Id;
                    NumArticle = value.NumArticle;
                    Name = value.Name;
                    Quantity = value.Quantity;
                    DateModification = value.DateModification;
                }
                else
                {
                    ClearFields();
                }

                ((RelayCommand)CommandeModifier).NotifyCanExecuteChanged();
                ((RelayCommand)CommandeSupprimer).NotifyCanExecuteChanged();
            }
        }
    }

    public ICommand CommandeAjouter { get; }
    public ICommand CommandeModifier { get; }
    public ICommand CommandeSupprimer { get; }

    public ObservableCollection<Article> Articles { get; } = new ObservableCollection<Article>();

    public ICollectionView ArticlesView { get; }

    public gestionArticlesViewModel()
    {
        
        ArticlesView = CollectionViewSource.GetDefaultView(Articles);
        ArticlesView.Filter = FilterArticles;

        
        CommandeAjouter = new RelayCommand(ExecuteCommandeAjouter);
        CommandeModifier = new RelayCommand(ExecuteCommandeModifier, CanExecuteCommandeModifier);
        CommandeSupprimer = new RelayCommand(ExecuteCommandeSupprimer, CanExecuteCommandeSupprimer);

        foreach (var article in _dataService.GetAll())
            Articles.Add(article);
    }

    private bool FilterArticles(object obj)
    {
        if (obj is Article article)
        {
            if (string.IsNullOrWhiteSpace(SearchText))
                return true;

            return article.Name.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0;
        }
        return false;
    }

    // Lors de l'ajout ou modification d'un article
    private void ExecuteCommandeAjouter()
    {
        if (!string.IsNullOrWhiteSpace(NumArticle))
        {
            var newArticle = new Article
            {
                NumArticle = NumArticle,
                Name = Name,
                Quantity = Quantity,
                DateModification = DateTime.Now //date
            };
            _dataService.Add(newArticle);
            Articles.Clear();
            foreach (var article in _dataService.GetAll())
                Articles.Add(article);
            ClearFields();
        }
    }

    private void ExecuteCommandeModifier()
    {
        if (SelectedArticle != null && !string.IsNullOrWhiteSpace(NumArticle))
        {
            SelectedArticle.NumArticle = NumArticle;
            SelectedArticle.Name = Name;
            SelectedArticle.Quantity = Quantity;
            SelectedArticle.DateModification = DateTime.Now;
            _dataService.Update(SelectedArticle);
            Articles.Clear();
            foreach (var article in _dataService.GetAll())
                Articles.Add(article);
            ArticlesView.Refresh();
        }
    }

    private void ExecuteCommandeSupprimer()
    {
        if (SelectedArticle != null)
        {
            _dataService.Delete(SelectedArticle.Id);
            Articles.Clear();
            foreach (var article in _dataService.GetAll())
                Articles.Add(article);
            ClearFields();
        }
    }

    private bool CanExecuteCommandeModifier() => SelectedArticle != null;
    private bool CanExecuteCommandeSupprimer() => SelectedArticle != null;

    private void ClearFields()
    {
        Id = 0;
        NumArticle = string.Empty;
        Name = string.Empty;
        Quantity = 0;
        DateModification = DateTime.Now;
        SelectedArticle = null;
    }
}
