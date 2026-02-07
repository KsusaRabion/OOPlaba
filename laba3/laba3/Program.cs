using System;
using System.Windows.Forms;

namespace laba3
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            DataStore.LoadEvents();
            Application.Run(new SeeCalendar()); 
        }
    }
}
