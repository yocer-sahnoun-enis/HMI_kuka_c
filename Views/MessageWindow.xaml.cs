using CommunityToolkit.Mvvm.Messaging;
using HMI_kuka.ViewModels;
using System.Windows;

namespace HMI_kuka.Views
{
    public partial class MessageWindow : Window
    {
        public static readonly DependencyProperty MessageProperty =
            DependencyProperty.Register("Message", typeof(string), typeof(MessageWindow));

        public string Message
        {
            get { return (string)GetValue(MessageProperty); }
            set { SetValue(MessageProperty, value); }
        }

        public MessageWindow(string message)
        {
            InitializeComponent();
            Message = message;
            DataContext = this;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void GoToAlarmes_Click(object sender, RoutedEventArgs e)
        {
            // Le message est maintenant bien celui défini dans ShellViewModel.cs
            WeakReferenceMessenger.Default.Send(new NavigateToAlarmesMessage());
            this.Close();
        }
    }

    //public class NavigateToAlarmesMessage { }
}