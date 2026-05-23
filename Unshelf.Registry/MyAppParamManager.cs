using Microsoft.Win32;

namespace Unshelf.Registry
{
    public class MyAppParamManager
    {
        private const string RegistryPath = @"SOFTWARE\Unshelf";
        private const string SettingsPath = @"SOFTWARE\Unshelf\Settings";
        private const string AppearancePath = @"SOFTWARE\Unshelf\Appearance";

        public static string DataFolderPath
        {
            get
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RegistryPath);
                return key?.GetValue("DataFolderPath") as string ?? @"C:\Unshelf\Data";
            }
            set
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RegistryPath);
                key.SetValue("DataFolderPath", value);
            }
        }

        public static int LastProfileId
        {
            get
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RegistryPath);
                return key?.GetValue("LastProfileId") is int id ? id : -1;
            }
            set
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RegistryPath);
                key.SetValue("LastProfileId", value);
            }
        }

        public static string Theme
        {
            get
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(AppearancePath);
                return key?.GetValue("Theme") as string ?? "Dark";
            }
            set
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(AppearancePath);
                key.SetValue("Theme", value);
            }
        }

        public static string PrimaryColor
        {
            get
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(AppearancePath);
                return key?.GetValue("PrimaryColor") as string ?? "#457CF4";
            }
            set
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(AppearancePath);
                key.SetValue("PrimaryColor", value);
            }
        }

        public static string WallpaperPath
        {
            get
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(AppearancePath);
                return key?.GetValue("WallpaperPath") as string ?? "";
            }
            set
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(AppearancePath);
                key.SetValue("WallpaperPath", value);
            }
        }
    }
}
