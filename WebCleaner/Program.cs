using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WebCleanerNS
{
    /// <summary>
    /// Main program for WebCleaner
    /// 
    /// Author: Dennis Lang - 2011
    /// https://landenlabs.com/
    /// </summary>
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
            Application.Run(new MainForm());
        }
    }
}
