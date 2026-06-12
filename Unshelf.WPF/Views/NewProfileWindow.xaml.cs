using System;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using Unshelf.Data.Models;
using Unshelf.WPF.Views;

namespace Unshelf.WPF.Views
{
    public partial class NewProfileWindow : Window
    {
        public Profile CreatedProfile { get; private set; } = new();
        private string? _avatarPath;

        public NewProfileWindow()
        {
            InitializeComponent();
        }

        private void BtnBrowseAvatar_Click(object sender, MouseButtonEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Images|*.jpg;*.jpeg;*.png;*.webp",
                Title = "Choisir un avatar"
            };
            if (dialog.ShowDialog() == true)
            {
                _avatarPath = dialog.FileName;
                txtAvatarPath.Text = dialog.SafeFileName;
            }
        }

        private void BtnCreate_Click(object sender, MouseButtonEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text)) return;

            CreatedProfile = new Profile
            {
                Id = new Random().Next(1000, 9999),
                Username = txtUsername.Text,
                AvatarPath = _avatarPath ?? "",
                CreatedDate = DateTime.Now,
            };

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