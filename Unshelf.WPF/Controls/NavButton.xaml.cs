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
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Unshelf.WPF.Controls
{
    /// <summary>
    /// Logique d'interaction pour NavButton.xaml
    /// </summary>
    public partial class NavButton : UserControl
    {
        // Icon

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register("Icon", typeof(ImageSource), typeof(NavButton),
                new PropertyMetadata(null, OnIconChanged));

        public ImageSource Icon
        {
            get => (ImageSource)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        private static void OnIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((NavButton)d).btnIcon.Source = (ImageSource)e.NewValue;

        // IsActive

        public static readonly DependencyProperty IsActiveProperty =
            DependencyProperty.Register("IsActive", typeof(bool), typeof(NavButton),
                new PropertyMetadata(false, OnIsActiveChanged));

        public bool IsActive
        {
            get => (bool)GetValue(IsActiveProperty);
            set => SetValue(IsActiveProperty, value);
        }

        private static void OnIsActiveChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            => ((NavButton)d).UpdateStyle();

        // Constructor

        public NavButton()
        {
            InitializeComponent();
            MouseEnter += (s, e) =>
            {
                if (!IsActive)
                    ButtonBorder.Background = new SolidColorBrush(Color.FromRgb(55, 55, 55));
                else
                    ButtonBorder.Opacity = 0.85;
            };
            MouseLeave += (s, e) =>
            {
                if (!IsActive)
                    ButtonBorder.Background = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0));
                else
                    ButtonBorder.Opacity = 1;
            };
        }

        // Hover

        private void ButtonBorder_MouseEnter(object sender, MouseEventArgs e)
        {
            if (!IsActive)
                ButtonBorder.Background = new SolidColorBrush(Color.FromRgb(42, 42, 42));
        }

        private void ButtonBorder_MouseLeave(object sender, MouseEventArgs e)
        {
            if (!IsActive)
                ButtonBorder.Background = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0));
        }

        // Active style

        private void UpdateStyle()
        {
            if (IsActive)
            {
                var brush = Application.Current.Resources["PrimaryBrush"] as SolidColorBrush
                            ?? new SolidColorBrush(Color.FromRgb(245, 87, 87));

                ButtonBorder.Background = brush;
                ButtonBorder.Effect = new DropShadowEffect
                {
                    Color = brush.Color,
                    BlurRadius = 32,
                    Opacity = 0.6,
                    ShadowDepth = 0
                };
            }
            else
            {
                ButtonBorder.Background = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0));
                ButtonBorder.Effect = null;
            }
        }
    }
}
