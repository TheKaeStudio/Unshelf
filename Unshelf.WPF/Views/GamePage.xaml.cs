using System;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Unshelf.Data.Models;
using Unshelf.WPF.Views;
using Unshelf.Registry;
using System.Windows;
using Unshelf.Data.Services;

namespace Unshelf.WPF.Views
{
    public partial class GamePage : UserControl
    {
        private Game _game;
        private Profile? _profile;

        public GamePage(Game game, Profile? profile = null)
        {
            InitializeComponent();
            _game = game;
            _profile = profile;
            LoadGame();
        }

        private void LoadGame()
        {
            txtTitle.Text = _game.Title;
            txtReleaseDate.Text = _game.ReleaseDate.ToString("MMM dd, yyyy");
            txtDescription.Text = _game.Description;
            txtPlatforms.Text = _game.Platform?.Name ?? "—";
            txtGenres.Text = _game.Genres.Count > 0
                ? string.Join(", ", _game.Genres.Select(g => g.ToString()))
                : "—";

            LoadImage(imgCover, _game.CoverPath);
            LoadImage(imgBanner, !string.IsNullOrEmpty(_game.BannerPath)
                ? _game.BannerPath : _game.CoverPath);

            if (!string.IsNullOrEmpty(_game.Platform?.LogoPath))
                LoadImage(imgPlatformLogo, _game.Platform.LogoPath);
        }

        private void LoadImage(System.Windows.Controls.Image img, string? path)
        {
            if (string.IsNullOrEmpty(path)) return;
            try { img.Source = new BitmapImage(new Uri(path, UriKind.Absolute)); }
            catch { }
        }

        private void BtnBack_Click(object sender, MouseButtonEventArgs e)
            => MainWindow.Instance?.NavigateTo(new LibraryPage(_profile ?? new Profile()));

        private void BtnEdit_Click(object sender, MouseButtonEventArgs e)
        {
            var dialog = new UpdateGameWindow(_game);
            dialog.Owner = Application.Current.MainWindow;
            if (dialog.ShowDialog() == true)
            {
                _game = dialog.UpdatedGame;
                DataService.UpdateGame(_game);
                LoadGame();
            }
        }

        private void BtnPlay_Click(object sender, MouseButtonEventArgs e)
        {
            if (string.IsNullOrEmpty(_game.ExePath)) return;

            if (_profile != null)
            {
                var progress = _profile.GameProgresses
                    .FirstOrDefault(gp => gp.GameId == _game.Id);

                if (progress != null)
                    progress.LastPlayed = DateTime.Now;
                else
                    _profile.GameProgresses.Add(new Unshelf.Data.Models.GameProgress
                    {
                        GameId = _game.Id,
                        Game = _game,
                        ProfileId = _profile.Id,
                        LastPlayed = DateTime.Now,
                        Status = Unshelf.Data.Enums.GameStatus.InProgress
                    });

                var profiles = DataService.LoadProfiles();
                var idx = profiles.FindIndex(p => p.Id == _profile.Id);
                if (idx >= 0) profiles[idx] = _profile;
                DataService.SaveProfiles(profiles);
            }

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = _game.ExePath,
                    UseShellExecute = true
                });
            }
            catch { }
        }

        private void BtnDelete_Click(object sender, MouseButtonEventArgs e)
        {
            var dialog = new DeleteGameWindow(_game.Title ?? "ce jeu");
            dialog.Owner = Application.Current.MainWindow;
            if (dialog.ShowDialog() == true)
            {
                DataService.DeleteGame(_game.Id);
                MainWindow.Instance?.NavigateTo(new LibraryPage(_profile ?? new Profile()));
            }
        }

        private void BtnFindOnline_Click(object sender, MouseButtonEventArgs e)
        {
            if (string.IsNullOrEmpty(_game.Title)) return;
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = $"https://www.google.com/search?q={Uri.EscapeDataString(_game.Title + " game")}",
                UseShellExecute = true
            });
        }

        private void BtnFavorite_Click(object sender, MouseButtonEventArgs e)
        {
            if (_profile == null || _game == null) return;

            _profile.FavoriteGames ??= new System.Collections.Generic.List<Game>();

            bool isFav = _profile.FavoriteGames.Any(g => g.Id == _game.Id);

            if (isFav)
                _profile.FavoriteGames.RemoveAll(g => g.Id == _game.Id);
            else
                _profile.FavoriteGames.Add(_game);

            // Sauvegarder
            var profiles = DataService.LoadProfiles();
            var idx = profiles.FindIndex(p => p.Id == _profile.Id);
            if (idx >= 0) profiles[idx] = _profile;
            DataService.SaveProfiles(profiles);

            UpdateFavoriteButton();
        }

        private void UpdateFavoriteButton()
        {
            bool isFav = _profile?.FavoriteGames?.Any(g => g.Id == _game.Id) == true;
            btnFavorite.Background = isFav
                ? new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Colors.White)
                : new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(30, 30, 30));
            txtFavorite.Foreground = isFav
                ? new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(30, 30, 30))
                : System.Windows.Media.Brushes.White;
            txtFavorite.Text = isFav ? "Delete from favorites" : "Add to favorites";
        }
    }
}