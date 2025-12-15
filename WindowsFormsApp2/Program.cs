// Program.cs

using System;
using System.Windows.Forms;
using WindowsFormsApp2;

namespace StudentManagementSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Change the startup form here
            Application.Run(new LoginForm());
        }
    }
}