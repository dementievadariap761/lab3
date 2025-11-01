using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace lab3
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Logger.Instance.Log("Запуск програми.");

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());

            Logger.Instance.Log("Завершення програми.");
        }
    }
}
