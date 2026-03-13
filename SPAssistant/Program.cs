using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SPAssistant
{
    static class Program
    {
        /// <summary>
        /// Entry of the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
