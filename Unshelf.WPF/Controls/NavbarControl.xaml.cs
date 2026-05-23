using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Unshelf.WPF.Controls
{
    /// <summary>
    /// Logique d'interaction pour NavbarControl.xaml
    /// </summary>
    public partial class NavbarControl : UserControl
    {
        public NavbarControl()
        {
            InitializeComponent();
        }

        private void BtnGames_Click(object sender, MouseButtonEventArgs e) { }
        private void BtnSettings_Click(object sender, MouseButtonEventArgs e) { }
        private void BtnPower_Click(object sender, MouseButtonEventArgs e) { }
    }
}
