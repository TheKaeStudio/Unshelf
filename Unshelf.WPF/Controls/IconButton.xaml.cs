using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Unshelf.WPF.Controls
{
    public partial class IconButton : UserControl
    {
        // ── Icon ─────────────────────────────────────────────────
        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register("Icon", typeof(ImageSource), typeof(IconButton),
                new PropertyMetadata(null, (d, e) =>
                {
                    var btn = (IconButton)d;
                    btn.btnIcon.Source = (ImageSource)e.NewValue;
                    btn.btnIcon.Visibility = e.NewValue != null
                        ? Visibility.Visible : Visibility.Collapsed;
                }));

        public ImageSource Icon
        {
            get => (ImageSource)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        // ── Text ─────────────────────────────────────────────────
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register("Text", typeof(string), typeof(IconButton),
                new PropertyMetadata("", (d, e) =>
                    ((IconButton)d).btnText.Text = (string)e.NewValue));

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        // ── Background ───────────────────────────────────────────
        public static readonly DependencyProperty BgColorProperty =
            DependencyProperty.Register("BgColor", typeof(string), typeof(IconButton),
                new PropertyMetadata("#2a2a2a", (d, e) =>
                {
                    var btn = (IconButton)d;
                    btn.UpdateBackground();
                }));

        public string BgColor
        {
            get => (string)GetValue(BgColorProperty);
            set => SetValue(BgColorProperty, value);
        }

        // ── TextColor ────────────────────────────────────────────
        public static readonly DependencyProperty TextColorProperty =
            DependencyProperty.Register("TextColor", typeof(string), typeof(IconButton),
                new PropertyMetadata("#FFFFFF", (d, e) =>
                {
                    var btn = (IconButton)d;
                    btn.btnText.Foreground = new SolidColorBrush(
                        (Color)ColorConverter.ConvertFromString((string)e.NewValue));
                }));

        public string TextColor
        {
            get => (string)GetValue(TextColorProperty);
            set => SetValue(TextColorProperty, value);
        }

        // ── Constructor ──────────────────────────────────────────
        public IconButton()
        {
            InitializeComponent();
            UpdateBackground();

            MouseEnter += (s, e) => ButtonBorder.Opacity = 0.8;
            MouseLeave += (s, e) => ButtonBorder.Opacity = 1.0;
        }

        private void UpdateBackground()
        {
            try
            {
                ButtonBorder.Background = new SolidColorBrush(
                    (Color)ColorConverter.ConvertFromString(BgColor));
            }
            catch { }
        }
    }
}