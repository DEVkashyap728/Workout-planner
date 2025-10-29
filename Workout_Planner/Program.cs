using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Workout_Planner
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string defaultFilePath = Application.StartupPath + "\\registration\\registration_data.txt";
            Application.Run(new login(defaultFilePath));
           // Application.Run(new Admin_feedback());
        }
    }
}
