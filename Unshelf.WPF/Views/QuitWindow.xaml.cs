using System.Windows;
using System.Windows.Input;

namespace Unshelf.WPF.Views
{
    public partial class QuitWindow : Window
    {
        public QuitWindow()
        {
            InitializeComponent();
        }

        private void BtnCancel_Click(object sender, MouseButtonEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnQuit_Click(object sender, MouseButtonEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}