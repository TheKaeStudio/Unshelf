using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Unshelf.Data.Models;
using Unshelf.Data.Services;

namespace Unshelf.WPF.Views
{
    public partial class ProfilePage : UserControl
    {
        private Profile _profile;

        public ProfilePage(Profile profile)
        {
            InitializeComponent();
            _profile = profile;
            LoadProfile();
        }

        private void LoadProfile()
        {
            // Avatar rond
            avatarBorder.Clip = new EllipseGeometry
            {
                Center = new Point(70, 70),
                RadiusX = 70,
                RadiusY = 70
            };
            avatarBorder.CornerRadius = new CornerRadius(70);

            if (!string.IsNullOrEmpty(_profile.AvatarPath))
            {
                try
                {
                    imgAvatar.Source = new BitmapImage(
                    new Uri(_profile.AvatarPath, UriKind.Absolute));
                }
                catch { }
            }

            txtUsername.Text = _profile.Username;
            txtCreationDate.Text = _profile.CreatedDate.ToString("dd.MM.yyyy");

            var lastProgress = _profile.GameProgresses
                .OrderByDescending(gp => gp.LastPlayed)
                .FirstOrDefault();
            txtLastActivity.Text = lastProgress != null
                ? lastProgress.LastPlayed.ToString("dd.MM.yyyy") : "—";

            var completed = _profile.GameProgresses
                .Count(gp => gp.Status == Unshelf.Data.Enums.GameStatus.Completed);
            txtCompletedGames.Text = completed.ToString();

            LoadPlatformLinks();
            LoadRecentGames();
            LoadFavorites();
        }

        private void LoadPlatformLinks()
        {
            PlatformLinksPanel.Children.Clear();

            foreach (var account in _profile.Accounts ?? new System.Collections.Generic.List<ProfileAccount>())
            {
                if (string.IsNullOrEmpty(account.ProfileUrl)) continue;

                var btn = new Border
                {
                    CornerRadius = new CornerRadius(20),
                    Padding = new Thickness(16, 10, 16, 10),
                    Margin = new Thickness(0, 0, 10, 0),
                    Background = new SolidColorBrush(Color.FromRgb(42, 42, 42)),
                    Cursor = Cursors.Hand
                };

                var sp = new StackPanel { Orientation = Orientation.Horizontal };

                if (!string.IsNullOrEmpty(account.Platform?.LogoPath))
                {
                    try
                    {
                        sp.Children.Add(new Image
                        {
                            Source = new BitmapImage(new Uri(account.Platform.LogoPath, UriKind.Absolute)),
                            Width = 18,
                            Height = 18,
                            Margin = new Thickness(0, 0, 8, 0)
                        });
                    }
                    catch { }
                }

                sp.Children.Add(new TextBlock
                {
                    Text = $"{account.Platform?.Name} Profile",
                    Foreground = Brushes.White,
                    FontSize = 14,
                    FontWeight = FontWeights.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center
                });

                btn.Child = sp;
                btn.MouseLeftButtonUp += (s, e) =>
                {
                    if (!string.IsNullOrEmpty(account.ProfileUrl))
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = account.ProfileUrl,
                            UseShellExecute = true
                        });
                };

                PlatformLinksPanel.Children.Add(btn);
            }
        }

        private void LoadRecentGames()
        {
            RecentGamesGrid.Children.Clear();

            var allGames = DataService.LoadGames();
            var recent = _profile.GameProgresses
                .OrderByDescending(gp => gp.LastPlayed)
                .Take(4)
                .ToList();

            for (int i = 0; i < recent.Count; i++)
            {
                var progress = recent[i];
                var game = allGames.FirstOrDefault(g => g.Id == progress.GameId);
                if (game == null) continue;

                var card = CreateRecentGameCard(game, progress);
                Grid.SetRow(card, i / 2);
                Grid.SetColumn(card, i % 2);
                RecentGamesGrid.Children.Add(card);
            }
        }

        private UIElement CreateRecentGameCard(Game game, GameProgress progress)
        {
            var border = new Border
            {
                CornerRadius = new CornerRadius(12),
                Background = new SolidColorBrush(Color.FromRgb(30, 30, 30)),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 0, 12, 12),
                Cursor = Cursors.Hand
            };

            var sp = new StackPanel { Orientation = Orientation.Horizontal };

            var coverBorder = new Border
            {
                Width = 70,
                Height = 90,
                CornerRadius = new CornerRadius(8),
                Background = new SolidColorBrush(Color.FromRgb(42, 42, 42)),
                Margin = new Thickness(0, 0, 14, 0)
            };
            coverBorder.Clip = new RectangleGeometry
            {
                RadiusX = 8,
                RadiusY = 8,
                Rect = new Rect(0, 0, 70, 90)
            };

            if (!string.IsNullOrEmpty(game.CoverPath))
            {
                try
                {
                    coverBorder.Child = new Image
                    {
                        Source = new BitmapImage(new Uri(game.CoverPath, UriKind.Absolute)),
                        Stretch = Stretch.UniformToFill
                    };
                }
                catch { }
            }

            sp.Children.Add(coverBorder);

            var info = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            info.Children.Add(new TextBlock
            {
                Text = game.Title,
                Foreground = Brushes.White,
                FontSize = 15,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 6)
            });
            info.Children.Add(new TextBlock
            {
                Text = $"Played for {(int)progress.HoursPlayed} hours or more",
                Foreground = new SolidColorBrush(Color.FromRgb(136, 136, 136)),
                FontSize = 13
            });

            sp.Children.Add(info);
            border.Child = sp;

            border.MouseLeftButtonUp += (s, e)
                => MainWindow.Instance?.NavigateTo(new GamePage(game, _profile));

            return border;
        }

        private void LoadFavorites()
        {
            FavoritesPanel.Children.Clear();

            var allGames = DataService.LoadGames();
            var favorites = _profile.FavoriteGames ?? new System.Collections.Generic.List<Game>();

            if (favorites.Count == 0)
            {
                FavoritesPanel.Children.Add(new TextBlock
                {
                    Text = "No favorites yet",
                    Foreground = new SolidColorBrush(Color.FromRgb(102, 102, 102)),
                    FontSize = 14,
                    Margin = new Thickness(0, 8, 0, 0)
                });
                return;
            }

            foreach (var favGame in favorites)
            {
                var game = allGames.FirstOrDefault(g => g.Id == favGame.Id);
                if (game == null) continue;

                var border = new Border
                {
                    Width = 160,
                    Height = 220,
                    CornerRadius = new CornerRadius(12),
                    Background = new SolidColorBrush(Color.FromRgb(42, 42, 42)),
                    Margin = new Thickness(0, 0, 12, 12),
                    Cursor = Cursors.Hand
                };
                border.Clip = new RectangleGeometry
                {
                    RadiusX = 12,
                    RadiusY = 12,
                    Rect = new Rect(0, 0, 160, 220)
                };

                if (!string.IsNullOrEmpty(game.CoverPath))
                {
                    try
                    {
                        border.Child = new Image
                        {
                            Source = new BitmapImage(new Uri(game.CoverPath, UriKind.Absolute)),
                            Stretch = Stretch.UniformToFill
                        };
                    }
                    catch { }
                }

                border.MouseLeftButtonUp += (s, e)
                    => MainWindow.Instance?.NavigateTo(new GamePage(game, _profile));

                FavoritesPanel.Children.Add(border);
            }
        }

        private void BtnBack_Click(object sender, MouseButtonEventArgs e)
            => MainWindow.Instance?.NavigateTo(new MainGamePage(_profile));

        private void BtnEditProfile_Click(object sender, MouseButtonEventArgs e)
        {
            var dialog = new EditProfileWindow(_profile);
            dialog.Owner = Application.Current.MainWindow;
            if (dialog.ShowDialog() == true)
            {
                _profile = dialog.UpdatedProfile;
                var profiles = DataService.LoadProfiles();
                var idx = profiles.FindIndex(p => p.Id == _profile.Id);
                if (idx >= 0) profiles[idx] = _profile;
                DataService.SaveProfiles(profiles);
                LoadProfile();
            }
        }
    }
}