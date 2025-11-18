using System.Windows;

namespace HMI_kuka.Views
{
    public partial class ResetConfirmationWindow : Window
    {
        public bool UserConfirmed { get; private set; }

        public ResetConfirmationWindow()
        {
            InitializeComponent();
        }

        private void Yes_Click(object sender, RoutedEventArgs e)
        {
            UserConfirmed = true;
            Close();
        }

        private void No_Click(object sender, RoutedEventArgs e)
        {
            UserConfirmed = false;
            Close();
        }
    }
}