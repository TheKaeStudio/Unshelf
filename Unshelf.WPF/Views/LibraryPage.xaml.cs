using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Unshelf.Data.Enums;
using Unshelf.Data.Models;
using Unshelf.Data.Services;
using Unshelf.WPF.Controls;

namespace Unshelf.WPF.Views
{
    public partial class LibraryPage : UserControl
    {
        private Profile _profile;
        private List<Game> _allGames = new();
        private List<Genre> _selectedGenres = new();
        private List<GameMode> _selectedModes = new();
        private List<GameStatus> _selectedStatuses = new();

        public LibraryPage(Profile profile)
        {
            InitializeComponent();
            _profile = profile;
            LoadGames();
            BuildFilterChips();
        }

        private void LoadGames()
        {
            _allGames = DataService.LoadGames();
            RenderGames(_allGames);
        }

        private void RenderGames(List<Game> games)
        {
            GamesPanel.Children.Clear();
            foreach (var game in games)
                GamesPanel.Children.Add(new LibraryGameCard(game));
        }

        private void BuildFilterChips()
        {
            foreach (Genre g in Enum.GetValues(typeof(Genre)))
                GenreFilters.Children.Add(CreateChip(g.ToString(),
                    () => ToggleFilter(_selectedGenres, g)));

            foreach (GameMode m in Enum.GetValues(typeof(GameMode)))
                ModeFilters.Children.Add(CreateChip(m.ToString(),
                    () => ToggleFilter(_selectedModes, m)));

            foreach (GameStatus s in Enum.GetValues(typeof(GameStatus)))
                StatusFilters.Children.Add(CreateChip(s.ToString(),
                    () => ToggleFilter(_selectedStatuses, s)));
        }

        private void ToggleFilter<T>(List<T> list, T value)
        {
            if (list.Contains(value)) list.Remove(value);
            else list.Add(value);
        }

        private Border CreateChip(string label, Action onToggle)
        {
            bool active = false;
            var chip = new Border
            {
                CornerRadius = new CornerRadius(24),
                Padding = new Thickness(12, 10, 12, 10),
                Margin = new Thickness(4),
                Background = new SolidColorBrush(Color.FromRgb(50, 50, 50)),
                Cursor = Cursors.Hand,
                Child = new TextBlock
                {
                    Text = label,
                    Foreground = Brushes.White,
                    FontSize = 14,
                    HorizontalAlignment = HorizontalAlignment.Center
                }
            };
            chip.MouseLeftButtonUp += (s, e) =>
            {
                active = !active;
                chip.Background = active
                    ? new SolidColorBrush(Color.FromRgb(59, 130, 246))
                    : new SolidColorBrush(Color.FromRgb(50, 50, 50));
                onToggle();
            };
            return chip;
        }

        private void BtnBack_Click(object sender, MouseButtonEventArgs e)
            => MainWindow.Instance?.NavigateTo(new MainGamePage(_profile));

        private void BtnFilter_Click(object sender, MouseButtonEventArgs e)
            => FilterOverlay.Visibility = Visibility.Visible;

        private void CloseFilter_Click(object sender, MouseButtonEventArgs e)
            => FilterOverlay.Visibility = Visibility.Collapsed;

        private void BtnApplyFilter_Click(object sender, MouseButtonEventArgs e)
        {
            FilterOverlay.Visibility = Visibility.Collapsed;

            var filtered = _allGames.Where(g =>
                (_selectedGenres.Count == 0 || g.Genres.Any(x => _selectedGenres.Contains(x))) &&
                (_selectedModes.Count == 0 || g.GameModes.Any(x => _selectedModes.Contains(x)))
            ).ToList();

            RenderGames(filtered);
        }

        private void BtnAddGame_Click(object sender, MouseButtonEventArgs e)
        {
            var dialog = new AddGameWindow();
            dialog.Owner = Application.Current.MainWindow;
            if (dialog.ShowDialog() == true)
            {
                DataService.AddGame(dialog.CreatedGame);
                LoadGames();
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var q = SearchBox.Text.ToLower();
            RenderGames(string.IsNullOrEmpty(q)
                ? _allGames
                : _allGames.Where(g => g.Title?.ToLower().Contains(q) == true).ToList());
        }

        private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
            => SearchPlaceholder.Visibility = Visibility.Collapsed;

        private void SearchBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(SearchBox.Text))
                SearchPlaceholder.Visibility = Visibility.Visible;
        }
    }
}