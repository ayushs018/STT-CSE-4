using System;
using System.Windows.Forms;
using OrderPipelineApp;

namespace WinFormsApp4
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
