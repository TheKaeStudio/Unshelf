using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Unshelf.Data.Models;
using Unshelf.WPF.Controls;

namespace Unshelf.WPF
{
    public partial class MainWindow : Window
    {
        private Point _dragStart;
        private bool _isDragging = false;
        private Game _activeGame;

        public ObservableCollection<Game> Games { get; set; } = new ObservableCollection<Game>();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            LoadTestGames();
            GameCardControl.OnCardExpanded += OnCardExpanded;
        }

        private void LoadTestGames()
        {
            Games.Add(new Game { Title = "Elden Ring", CoverPath = "https://media.rawg.io/media/games/7cf/7cfc9220b401b7a300e409e539c9afd5.jpg" });
            Games.Add(new Game { Title = "Valorant", CoverPath = "https://media.rawg.io/media/games/9fa/9fa63622543e5d4f6d99aa9d73b043de.jpg" });
            Games.Add(new Game { Title = "Cyberpunk 2077", CoverPath = "https://media.rawg.io/media/games/26d/26d4437715bee60138dab4a7c8c59c92.jpg" });
            Games.Add(new Game { Title = "Hollow Knight", CoverPath = "https://media.rawg.io/media/games/4cf/4cfc6b7f1850590a4634b08bfab308ab.jpg" });
            Games.Add(new Game { Title = "Elden Ring", CoverPath = "https://media.rawg.io/media/games/7cf/7cfc9220b401b7a300e409e539c9afd5.jpg" });
            Games.Add(new Game { Title = "Valorant", CoverPath = "https://media.rawg.io/media/games/9fa/9fa63622543e5d4f6d99aa9d73b043de.jpg" });
            Games.Add(new Game { Title = "Cyberpunk 2077", CoverPath = "https://media.rawg.io/media/games/26d/26d4437715bee60138dab4a7c8c59c92.jpg" });
            Games.Add(new Game { Title = "Hollow Knight", CoverPath = "https://media.rawg.io/media/games/4cf/4cfc6b7f1850590a4634b08bfab308ab.jpg" });

            foreach (var game in Games)
            {
                GameGrid.Children.Add(new GameCardControl(game));
            }
        }

        // Banner
        private void OnCardExpanded(GameCardControl card)
        {
            _activeGame = card.ActiveGame;
            txtBannerTitle.Text = _activeGame.Title;

            string imagePath = !string.IsNullOrEmpty(_activeGame.BannerPath)
                ? _activeGame.BannerPath
                : _activeGame.CoverPath;

            if (!string.IsNullOrEmpty(imagePath))
                imgBanner.Source = new BitmapImage(
                    new Uri(imagePath, UriKind.Absolute));
            else
                imgBanner.Source = null;
        }

        private void BtnBannerPlay_Click(object sender, MouseButtonEventArgs e)
        {
            if (_activeGame == null || string.IsNullOrEmpty(_activeGame.ExePath)) return;
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = _activeGame.ExePath,
                UseShellExecute = true
            });
        }

        private void BtnBannerInfo_Click(object sender, MouseButtonEventArgs e) { }
        private void BtnBannerObj_Click(object sender, MouseButtonEventArgs e) { }

        // Scroll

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
            double diff = _dragStart.X - current.X;
            GameScrollViewer.ScrollToHorizontalOffset(
                GameScrollViewer.HorizontalOffset + diff);
            _dragStart = current;
        }

        private void GameScrollViewer_MouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            GameScrollViewer.ReleaseMouseCapture();
        }
    }
}