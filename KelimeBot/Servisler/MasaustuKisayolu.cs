using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace KelimeBot.Servisler
{
    /// <summary>Çalışan programın masaüstü kısayolunu oluşturur.</summary>
    public static class MasaustuKisayolu
    {
        public static void Olustur()
        {
            string masaustu = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string dosya = Path.Combine(masaustu, Application.ProductName + ".lnk");

            // Kısayol dosyasını Windows'un kendi nesnesi (WScript.Shell) yazar
            Type tur = Type.GetTypeFromProgID("WScript.Shell", true);
            object kabuk = Activator.CreateInstance(tur);
            object kisayol = null;
            try
            {
                kisayol = tur.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, kabuk, new object[] { dosya });
                Ata(kisayol, "TargetPath", Application.ExecutablePath);
                Ata(kisayol, "WorkingDirectory", Application.StartupPath);
                Ata(kisayol, "IconLocation", Application.ExecutablePath + ",0");
                Ata(kisayol, "Description", "Yapay zeka destekli İngilizce kelime uygulaması");
                kisayol.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, kisayol, null);
            }
            finally
            {
                if (kisayol != null) Marshal.FinalReleaseComObject(kisayol);
                Marshal.FinalReleaseComObject(kabuk);
            }
        }

        private static void Ata(object nesne, string ozellik, string deger)
        {
            nesne.GetType().InvokeMember(ozellik, BindingFlags.SetProperty, null, nesne, new object[] { deger });
        }
    }
}
