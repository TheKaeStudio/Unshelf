using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using Unshelf.Data.Models;

namespace Unshelf.WPF.Views
{
    public partial class EditProfileWindow : Window
    {
        public Profile UpdatedProfile { get; private set; }
        private string? _avatarPath;

        public EditProfileWindow(Profile profile)
        {
            InitializeComponent();
            UpdatedProfile = profile;
            _avatarPath = profile.AvatarPath;
            txtUsername.Text = profile.Username;
            txtAvatarPath.Text = profile.AvatarPath ?? "Aucun avatar";
        }

        private void BtnBrowseAvatar_Click(object sender, MouseButtonEventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "Images|*.jpg;*.jpeg;*.png;*.webp" };
            if (dialog.ShowDialog() == true)
            {
                _avatarPath = dialog.FileName;
                txtAvatarPath.Text = dialog.SafeFileName;
            }
        }

        private void BtnSave_Click(object sender, MouseButtonEventArgs e)
        {
            UpdatedProfile.Username = txtUsername.Text;
            UpdatedProfile.AvatarPath = _avatarPath;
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