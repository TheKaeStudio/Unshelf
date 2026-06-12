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
    public partial class UpdateGameWindow : Window
    {
        public Game UpdatedGame { get; private set; }
        private string? _exePath;
        private List<Genre> _selectedGenres = new();
        private List<GameMode> _selectedModes = new();

        public UpdateGameWindow(Game game)
        {
            InitializeComponent();
            UpdatedGame = game;

            // Pré-remplir
            txtTitle.Text = game.Title;
            txtDescription.Text = game.Description;
            txtCoverPath.Text = game.CoverPath;
            txtExePath.Text = game.ExePath ?? "Aucun fichier";
            _exePath = game.ExePath;
            dpReleaseDate.SelectedDate = game.ReleaseDate;

            _selectedGenres = new List<Genre>(game.Genres);
            _selectedModes = new List<GameMode>(game.GameModes);

            BuildChips();
        }

        private void BuildChips()
        {
            foreach (Genre g in Enum.GetValues(typeof(Genre)))
                GenrePanel.Children.Add(CreateChip(g.ToString(), _selectedGenres.Contains(g),
                    () => ToggleFilter(_selectedGenres, g)));

            foreach (GameMode m in Enum.GetValues(typeof(GameMode)))
                ModePanel.Children.Add(CreateChip(m.ToString(), _selectedModes.Contains(m),
                    () => ToggleFilter(_selectedModes, m)));
        }

        private void ToggleFilter<T>(List<T> list, T value)
        {
            if (list.Contains(value)) list.Remove(value);
            else list.Add(value);
        }

        private Border CreateChip(string label, bool preselected, Action onToggle)
        {
            bool active = preselected;
            var chip = new Border
            {
                CornerRadius = new CornerRadius(20),
                Padding = new Thickness(12, 6, 12, 6),
                Margin = new Thickness(0, 0, 8, 8),
                Background = preselected
                    ? new SolidColorBrush(Color.FromRgb(59, 130, 246))
                    : new SolidColorBrush(Color.FromRgb(50, 50, 50)),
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

        private void BtnSave_Click(object sender, MouseButtonEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text)) return;

            UpdatedGame.Title = txtTitle.Text;
            UpdatedGame.Description = txtDescription.Text;
            UpdatedGame.CoverPath = txtCoverPath.Text;
            UpdatedGame.ExePath = _exePath ?? UpdatedGame.ExePath;
            UpdatedGame.ReleaseDate = dpReleaseDate.SelectedDate ?? DateTime.Now;
            UpdatedGame.Genres = new List<Genre>(_selectedGenres);
            UpdatedGame.GameModes = new List<GameMode>(_selectedModes);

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