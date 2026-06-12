using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Unshelf.Data.Models;
using Unshelf.Data.Services;
using Unshelf.WPF.Views;

namespace Unshelf.WPF.Views
{
    public partial class ProfileSelectionPage : UserControl
    {
        private List<Profile> _profiles = new();

        public ProfileSelectionPage()
        {
            InitializeComponent();
            LoadProfiles();
        }

        private void LoadProfiles()
        {
            _profiles = DataService.LoadProfiles();
            RenderProfiles();
        }

        private void RenderProfiles()
        {
            ProfilesPanel.Children.Clear();

            foreach (var profile in _profiles)
                ProfilesPanel.Children.Add(CreateProfileButton(profile));

            ProfilesPanel.Children.Add(CreateNewProfileButton());
        }

        private UIElement CreateProfileButton(Profile profile)
        {
            var stack = new StackPanel
            {
                Margin = new Thickness(24, 0, 24, 0),
                Cursor = Cursors.Hand,
                Width = 140
            };

            var avatarBorder = new Border
            {
                Width = 120,
                Height = 120,
                CornerRadius = new CornerRadius(60),
                Background = new SolidColorBrush(Color.FromRgb(42, 42, 42)),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 12),
            };

            avatarBorder.Clip = new EllipseGeometry
            {
                Center = new Point(60, 60),
                RadiusX = 60,
                RadiusY = 60
            };

            if (!string.IsNullOrEmpty(profile.AvatarPath))
            {
                try
                {
                    avatarBorder.Child = new System.Windows.Controls.Image
                    {
                        Source = new BitmapImage(new System.Uri(profile.AvatarPath, System.UriKind.Absolute)),
                        Stretch = Stretch.UniformToFill
                    };
                }
                catch { }
            }

            stack.MouseEnter += (s, e) =>
                avatarBorder.Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = Colors.White,
                    BlurRadius = 20,
                    Opacity = 0.3,
                    ShadowDepth = 0
                };
            stack.MouseLeave += (s, e) => avatarBorder.Effect = null;

            stack.MouseLeftButtonUp += (s, e) =>
                MainWindow.Instance?.NavigateTo(new MainGamePage(profile));

            var name = new TextBlock
            {
                Text = profile.Username,
                Foreground = Brushes.White,
                FontSize = 16,
                FontWeight = FontWeights.Medium,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            stack.Children.Add(avatarBorder);
            stack.Children.Add(name);
            return stack;
        }

        private UIElement CreateNewProfileButton()
        {
            var stack = new StackPanel
            {
                Margin = new Thickness(24, 0, 24, 0),
                Cursor = Cursors.Hand,
                Width = 140
            };

            var border = new Border
            {
                Width = 120,
                Height = 120,
                CornerRadius = new CornerRadius(60),
                Background = new SolidColorBrush(Color.FromRgb(42, 42, 42)),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 12),
                Child = new TextBlock
                {
                    Text = "+",
                    FontSize = 48,
                    Foreground = new SolidColorBrush(Color.FromRgb(180, 180, 180)),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };

            stack.MouseEnter += (s, e) =>
                border.Background = new SolidColorBrush(Color.FromRgb(60, 60, 60));
            stack.MouseLeave += (s, e) =>
                border.Background = new SolidColorBrush(Color.FromRgb(42, 42, 42));

            stack.MouseLeftButtonUp += (s, e) =>
            {
                var dialog = new NewProfileWindow();
                dialog.Owner = Application.Current.MainWindow;
                if (dialog.ShowDialog() == true)
                {
                    DataService.AddProfile(dialog.CreatedProfile);
                    LoadProfiles();
                }
            };

            var name = new TextBlock
            {
                Text = "New Profile",
                Foreground = new SolidColorBrush(Color.FromRgb(180, 180, 180)),
                FontSize = 16,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            stack.Children.Add(border);
            stack.Children.Add(name);
            return stack;
        }
    }
}