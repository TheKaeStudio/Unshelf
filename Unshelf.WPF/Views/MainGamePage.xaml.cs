using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Unshelf.Data.Models;
using Unshelf.Data.Services;
using Unshelf.WPF.Controls;

namespace Unshelf.WPF.Views
{
    public partial class MainGamePage : UserControl
    {
        private Point _dragStart;
        private bool _isDragging = false;
        private Game? _activeGame;
        private Profile _profile;

        public MainGamePage(Profile profile)
        {
            InitializeComponent();
            _profile = profile;
            GameCardControl.OnCardExpanded += OnCardExpanded;

            Navbar.OnLibraryClicked += () =>
                MainWindow.Instance?.NavigateTo(new LibraryPage(_profile));

            Navbar.OnProfileClicked += () =>
                MainWindow.Instance?.NavigateTo(new ProfilePage(_profile));

            Loaded += (s, e) => LoadGames();
        }

        private void LoadGames()
        {
            GameGrid.Children.Clear();

            var games = DataService.LoadGames();

            if (games.Count == 0)
            {
                BannerGrid.Visibility = Visibility.Collapsed;
                EmptyState.Visibility = Visibility.Visible;
                GameScrollViewer.Visibility = Visibility.Collapsed;
                return;
            }

            BannerGrid.Visibility = Visibility.Visible;
            EmptyState.Visibility = Visibility.Collapsed;
            GameScrollViewer.Visibility = Visibility.Visible;


            EmptyState.Visibility = Visibility.Collapsed;
            GameScrollViewer.Visibility = Visibility.Visible;

            var sorted = games
                .OrderByDescending(g =>
                {
                    var progress = _profile.GameProgresses
                        .FirstOrDefault(gp => gp.GameId == g.Id);
                    return progress?.LastPlayed ?? DateTime.MinValue;
                })
                .ToList();

            foreach (var game in sorted)
                GameGrid.Children.Add(new GameCardControl(game));

            if (GameGrid.Children.Count > 0)
                ((GameCardControl)GameGrid.Children[0]).Expand();
        }

        private void BtnEmptyAddGame_Click(object sender, MouseButtonEventArgs e)
        {
            var dialog = new AddGameWindow();
            dialog.Owner = Application.Current.MainWindow;
            if (dialog.ShowDialog() == true)
            {
                DataService.AddGame(dialog.CreatedGame);
                LoadGames();
            }
        }

        private void OnCardExpanded(GameCardControl card)
        {
            _activeGame = card.ActiveGame;
            txtBannerTitle.Text = _activeGame?.Title;

            string? imagePath = !string.IsNullOrEmpty(_activeGame?.BannerPath)
                ? _activeGame.BannerPath
                : _activeGame?.CoverPath;

            if (!string.IsNullOrEmpty(imagePath))
                imgBanner.Source = new BitmapImage(new Uri(imagePath, UriKind.Absolute));
            else
                imgBanner.Source = null;
        }

        private void BtnBannerPlay_Click(object sender, MouseButtonEventArgs e)
        {
            if (_activeGame == null || string.IsNullOrEmpty(_activeGame.ExePath)) return;

            // Mettre à jour LastPlayed dans le profil
            var progress = _profile.GameProgresses
                .FirstOrDefault(gp => gp.GameId == _activeGame.Id);

            if (progress != null)
            {
                progress.LastPlayed = DateTime.Now;
            }
            else
            {
                // Créer un nouveau GameProgress si n'existe pas encore
                _profile.GameProgresses.Add(new Unshelf.Data.Models.GameProgress
                {
                    GameId = _activeGame.Id,
                    Game = _activeGame,
                    ProfileId = _profile.Id,
                    LastPlayed = DateTime.Now,
                    Status = Unshelf.Data.Enums.GameStatus.InProgress
                });
            }

            // Sauvegarder le profil
            var profiles = DataService.LoadProfiles();
            var idx = profiles.FindIndex(p => p.Id == _profile.Id);
            if (idx >= 0) profiles[idx] = _profile;
            DataService.SaveProfiles(profiles);

            // Recharger la liste des jeux pour mettre à jour l'ordre
            LoadGames();

            // Lancer le jeu
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = _activeGame.ExePath,
                    UseShellExecute = true
                });
            }
            catch { }
        }

        private void BtnBannerInfo_Click(object sender, MouseButtonEventArgs e)
        {
            if (_activeGame == null) return;
            MainWindow.Instance?.NavigateTo(new GamePage(_activeGame, _profile));
        }

        private void BtnBannerObj_Click(object sender, MouseButtonEventArgs e) { }

        private void GameScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            GameScrollViewer.ScrollToHorizontalOffset(
                GameScrollViewer.HorizontalOffset - e.Delta);
            e.Handled = true;
        }

        private void GameScrollViewer_MouseDown(object sender, MouseButtonEventArgs e)
        {
            _isDragging = true;
            _dragStart = e.GetPosition(GameScrollViewer);
            GameScrollViewer.CaptureMouse();
        }

        private void GameScrollViewer_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDragging) return;
            Point current = e.GetPosition(GameScrollViewer);
            GameScrollViewer.ScrollToHorizontalOffset(
                GameScrollViewer.HorizontalOffset + (_dragStart.X - current.X));
            _dragStart = current;
        }

        private void GameScrollViewer_MouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            GameScrollViewer.ReleaseMouseCapture();
        }
    }
}