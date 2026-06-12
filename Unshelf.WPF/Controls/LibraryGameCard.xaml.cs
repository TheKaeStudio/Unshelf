using System;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Unshelf.Data.Models;
using Unshelf.WPF.Views;

namespace Unshelf.WPF.Controls
{
    public partial class LibraryGameCard : UserControl
    {
        private Game _game;

        public LibraryGameCard(Game game)
        {
            InitializeComponent();
            _game = game;
            txtTitle.Text = game.Title;
            LoadCover(game.CoverPath);
        }

        private void LoadCover(string? path)
        {
            if (string.IsNullOrEmpty(path)) return;
            try { imgCover.Source = new BitmapImage(new Uri(path, UriKind.Absolute)); }
            catch { }
        }

        private void OnClick(object sender, MouseButtonEventArgs e)
            => MainWindow.Instance?.NavigateTo(new GamePage(_game));
    }
}