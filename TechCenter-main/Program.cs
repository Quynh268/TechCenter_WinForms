using QuestPDF.Infrastructure;

namespace TechCenter_main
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
            QuestPDF.Settings.License = LicenseType.Community;
            ApplicationConfiguration.Initialize();

            Application.Run(new frmMain(1, "admin@123"));
            //Application.Run(new frmLogin());
        }
    }
}