using System.IO;
using System.Windows;
using System.Windows.Media;
using Unshelf.Registry;

namespace Unshelf.WPF
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Créer le dossier de données
            string folder = MyAppParamManager.DataFolderPath;
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            // Appliquer la couleur primaire depuis la registry
            ApplyPrimaryColor(MyAppParamManager.PrimaryColor);
        }

        public static void ApplyPrimaryColor(string hexColor)
        {
            try
            {
                var color = (Color)ColorConverter.ConvertFromString(hexColor);
                Application.Current.Resources["PrimaryBrush"] =
                    new SolidColorBrush(color);
            }
            catch { }
        }
    }
}