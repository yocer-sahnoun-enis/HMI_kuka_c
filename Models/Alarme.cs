using CommunityToolkit.Mvvm.ComponentModel;

namespace HMI_kuka.Models
{
    public partial class Alarme : ObservableObject 
    {
        [ObservableProperty]
        private int id;

        [ObservableProperty]
        private DateTime temps;

        [ObservableProperty]
        private string message;

        [ObservableProperty]
        private string description;

        [ObservableProperty]
        private string source;
    }
}