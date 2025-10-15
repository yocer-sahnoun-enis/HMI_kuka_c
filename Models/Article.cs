using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace HMI_kuka.Models
{
    public class Article : ObservableObject
    {
        private int _id;
        private string _name = string.Empty;
        private int _quantity;
        private DateTime _dateModification = DateTime.Now;
        private string _numArticle = string.Empty;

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
    }
}