using KutuphaneOtomasyonu.SunumKatmani;

namespace KutuphaneOtomasyonu
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        

        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            // ApplicationConfiguration.Initialize();
            // Eskisi: Application.Run(new SunumKatmani.UyeFormu());
            // Application.Run(new KutuphaneOtomasyonu.SunumKatmani.KitapFormu());
            // Application.Run(new KutuphaneOtomasyonu.SunumKatmani.EmanetFormu());
            // Eskisi: Application.Run(new EmanetFormu());
            // Application.Run(new KutuphaneOtomasyonu.SunumKatmani.İadeFormu());
            // Application.Run(new IstatistikFormu());
            // Program.cs içeriği
            // Application.Run(new KutuphaneOtomasyonu.SunumKatmani.pnlIcerik());
            Application.Run(new KutuphaneOtomasyonu.SunumKatmani.LoginFormu());
        }

        

        /*
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Proje senin verdiğin isimle (AnaForm) başlasın
            Application.Run(new KutuphaneOtomasyonu.SunumKatmani.AnaForm());
        }

        */

    }
}