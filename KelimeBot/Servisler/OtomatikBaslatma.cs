using System.Windows.Forms;
using Microsoft.Win32;

namespace KelimeBot.Servisler
{
    /// <summary>Widget'ın Windows ile birlikte açılmasını sağlar (yalnızca bu kullanıcı için).</summary>
    public static class OtomatikBaslatma
    {
        private const string Anahtar = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string Ad = "Wordlet";

        public static bool Acik
        {
            get
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(Anahtar))
                    return k != null && k.GetValue(Ad) != null;
            }
            set
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(Anahtar))
                {
                    k.DeleteValue("KelimeBot", false); // programın eski adıyla kalan kayıt
                    if (value) k.SetValue(Ad, "\"" + Application.ExecutablePath + "\" " + Program.WidgetParametresi);
                    else k.DeleteValue(Ad, false);
                }
            }
        }
    }
}
