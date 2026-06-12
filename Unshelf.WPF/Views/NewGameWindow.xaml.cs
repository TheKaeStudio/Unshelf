using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using Unshelf.Data.Enums;
using Unshelf.Data.Models;

namespace Unshelf.WPF.Views
{
    public partial class AddGameWindow : Window
    {
        public Game CreatedGame { get; private set; } = new();
        private string? _exePath;
        private List<Genre> _selectedGenres = new();
        private List<GameMode> _selectedModes = new();

        public AddGameWindow()
        {
            InitializeComponent();
            BuildChips();
        }

        private void BuildChips()
        {
            foreach (Genre g in Enum.GetValues(typeof(Genre)))
                GenrePanel.Children.Add(CreateChip(g.ToString(), () => ToggleFilter(_selectedGenres, g)));

            foreach (GameMode m in Enum.GetValues(typeof(GameMode)))
                ModePanel.Children.Add(CreateChip(m.ToString(), () => ToggleFilter(_selectedModes, m)));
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
                CornerRadius = new CornerRadius(20),
                Padding = new Thickness(12, 6, 12, 6),
                Margin = new Thickness(0, 0, 8, 8),
                Background = new SolidColorBrush(Color.FromRgb(50, 50, 50)),
                Cursor = Cursors.Hand,
                Child = new TextBlock
                {
                    Text = label,
                    Foreground = Brushes.White,
                    FontSize = 13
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

        private void BtnBrowseCover_Click(object sender, MouseButtonEventArgs e)
        {
            var dialog = new OpenFileDialog { Filter = "Images|*.jpg;*.jpeg;*.png;*.webp" };
            if (dialog.ShowDialog() == true)
                txtCoverPath.Text = dialog.FileName;
        }

        private void BtnBrowseExe_Click(object sender, MouseButtonEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Jeux|*.exe;*.lnk;*.url|Tous|*.*",
                Title = "Sélectionner le jeu"
            };
            if (dialog.ShowDialog() == true)
            {
                _exePath = dialog.FileName;
                txtExePath.Text = dialog.SafeFileName;
            }
        }

        private void BtnAdd_Click(object sender, MouseButtonEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text)) return;

            CreatedGame = new Game
            {
                Id = new Random().Next(1000, 9999),
                Title = txtTitle.Text,
                Description = txtDescription.Text,
                CoverPath = txtCoverPath.Text,
                ExePath = _exePath ?? "",
                ReleaseDate = dpReleaseDate.SelectedDate ?? DateTime.Now,
                Genres = new List<Genre>(_selectedGenres),
                GameModes = new List<GameMode>(_selectedModes),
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