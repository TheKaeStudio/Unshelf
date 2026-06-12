using System;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows;
using Unshelf.WPF.Views;

namespace Unshelf.WPF.Controls
{
    public partial class NavbarControl : UserControl
    {
        public event Action? OnLibraryClicked;
        public event Action? OnProfileClicked;

        public NavbarControl()
        {
            InitializeComponent();
        }

        private void SetActive(NavButton active)
        {
            NavButton[] all = { btnGames, btnLibrary, btnProfiles, btnSettings, btnPower };
            foreach (var btn in all)
                btn.IsActive = false;

            active.IsActive = true;
        }

        private void BtnGames_Click(object sender, MouseButtonEventArgs e)
            => SetActive(btnGames);

        private void BtnProfiles_Click(object sender, MouseButtonEventArgs e)
        {
            SetActive(btnProfiles);
            OnProfileClicked?.Invoke();
        }

        private void BtnLibrary_Click(object sender, MouseButtonEventArgs e)
        {
            SetActive(btnLibrary);
            OnLibraryClicked?.Invoke();
        }

        private void BtnSettings_Click(object sender, MouseButtonEventArgs e)
        {
            SetActive(btnSettings);
            var dialog = new SettingsWindow();
            dialog.Owner = Application.Current.MainWindow;
            dialog.ShowDialog();
            SetActive(btnGames); // retour à l'état normal
        }

        private void BtnPower_Click(object sender, MouseButtonEventArgs e)
        {
            var dialog = new QuitWindow();
            dialog.Owner = Application.Current.MainWindow;
            dialog.ShowDialog();
        }
    }
}