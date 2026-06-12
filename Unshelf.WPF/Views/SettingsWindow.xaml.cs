using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using Unshelf.Registry;

namespace Unshelf.WPF.Views
{
    public partial class SettingsWindow : Window
    {
        private string _selectedColor;
        private string _dataFolder;

        private readonly string[] _colors = {
            "#F55757", // Rouge (défaut)
            "#3b82f6", // Bleu
            "#22c55e", // Vert
            "#f59e0b", // Orange
            "#8b5cf6", // Violet
            "#ec4899", // Rose
            "#14b8a6", // Teal
        };

        public SettingsWindow()
        {
            InitializeComponent();
            _selectedColor = MyAppParamManager.PrimaryColor;
            _dataFolder = MyAppParamManager.DataFolderPath;

            txtDataFolder.Text = _dataFolder;
            BuildColorPicker();
        }

        private void BuildColorPicker()
        {
            ColorPanel.Children.Clear();

            foreach (var color in _colors)
            {
                bool isSelected = color == _selectedColor;

                var circle = new Border
                {
                    Width = 40,
                    Height = 40,
                    CornerRadius = new CornerRadius(20),
                    Background = new SolidColorBrush(
                        (Color)ColorConverter.ConvertFromString(color)),
                    Margin = new Thickness(0, 0, 10, 10),
                    Cursor = Cursors.Hand,
                    BorderBrush = isSelected ? Brushes.White : Brushes.Transparent,
                    BorderThickness = new Thickness(isSelected ? 3 : 0)
                };

                var colorCopy = color;
                circle.MouseLeftButtonUp += (s, e) =>
                {
                    _selectedColor = colorCopy;
                    BuildColorPicker(); // refresh pour mettre à jour la sélection
                };

                ColorPanel.Children.Add(circle);
            }
        }

        private void BtnBrowseFolder_Click(object sender, MouseButtonEventArgs e)
        {
            var dialog = new OpenFolderDialog
            {
                Title = "Choisir le dossier de données"
            };
            if (dialog.ShowDialog() == true)
            {
                _dataFolder = dialog.FolderName;
                txtDataFolder.Text = _dataFolder;
            }
        }

        private void BtnSave_Click(object sender, MouseButtonEventArgs e)
        {
            MyAppParamManager.PrimaryColor = _selectedColor;
            MyAppParamManager.DataFolderPath = _dataFolder;
            App.ApplyPrimaryColor(_selectedColor); // applique immédiatement
            DialogResult = true;
            Close();
        }

        private void BtnClose_Click(object sender, MouseButtonEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}