using project_for_algorethem;
using System;
using System.Windows.Forms;

namespace SortingComparer
{
    static class Program
    {
        /// <summary>
        /// نقطة البداية للتطبيق.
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