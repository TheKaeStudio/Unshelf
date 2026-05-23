using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Unshelf.Data.Models;

namespace Unshelf.WPF.Controls
{
    public partial class GameCardControl : UserControl
    {
        private Game _game;
        private bool _isExpanded = false;
        public Game ActiveGame => _game;

        public static event Action<GameCardControl> OnCardExpanded;

        public GameCardControl(Game game)
        {
            InitializeComponent();
            _game = game;

            OnCardExpanded += (expandedCard) =>
            {
                if (expandedCard != this && _isExpanded)
                    Collapse();
            };

            imgCover.Source = new BitmapImage(
                new Uri("https://sm.ign.com/t/ign_ap/cover/e/elden-ring/elden-ring_t2fe.1200.jpg",
                UriKind.Absolute));

            if (!string.IsNullOrEmpty(game.CoverPath))
                imgCover.Source = new BitmapImage(new Uri(game.CoverPath, UriKind.Absolute));
        }

        private void OnClick(object sender, MouseButtonEventArgs e)
        {
            if (!_isExpanded)
                Expand();
        }

        public void Expand()
        {
            _isExpanded = true;
            Width = 420;
            Height = 420;
            CardBorder.BorderBrush = new SolidColorBrush(Color.FromRgb(245, 87, 87));
            ImageBorder.Clip = new RectangleGeometry
            {
                RadiusX = 28,
                RadiusY = 28,
                Rect = new Rect(0, 0, 396, 396)
            };
            OnCardExpanded?.Invoke(this);
        }

        public void Collapse()
        {
            _isExpanded = false;
            Width = 320;
            Height = 320;
            CardBorder.BorderBrush = new SolidColorBrush(Colors.Transparent);
            ImageBorder.Clip = new RectangleGeometry
            {
                RadiusX = 28,
                RadiusY = 28,
                Rect = new Rect(0, 0, 296, 296)
            };
        }
    }
}