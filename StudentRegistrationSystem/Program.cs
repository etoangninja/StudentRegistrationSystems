using System;
using System.Windows.Forms;

namespace StudentRegistrationSystem
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // MAG-LOGIN MUNA
            Application.Run(new Login());
        }
    }
}