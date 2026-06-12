using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Unshelf.Data.Models;
using Unshelf.WPF.Controls;
using Unshelf.WPF.Views;

namespace Unshelf.WPF
{
    public partial class MainWindow : Window
    {
        public static MainWindow? Instance { get; private set; }

        public MainWindow()
        {
            InitializeComponent();
            Instance = this;
            NavigateTo(new ProfileSelectionPage());
        }

        public void NavigateTo(UserControl page)
        {
            MainContent.Content = page;
        }
    }
}