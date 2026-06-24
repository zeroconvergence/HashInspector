using HashInspectorApp;
using HashInspectorApp.Algorithms;
using HashInspectorApp.Models;
using HashInspectorApp.Services;
using HashInspectorApp.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IntegrityCheckerApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new Form1());
        }
    }
}