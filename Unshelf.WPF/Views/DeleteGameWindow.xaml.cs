using System.Windows;
using System.Windows.Input;

namespace Unshelf.WPF.Views
{
    public partial class DeleteGameWindow : Window
    {
        public DeleteGameWindow(string gameTitle)
        {
            InitializeComponent();
            txtMessage.Text = $"Supprimer \"{gameTitle}\" ?";
        }

        private void BtnDelete_Click(object sender, MouseButtonEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, MouseButtonEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}