using System;
using System.Windows.Forms;
using InfinityCalc.Forms;

namespace InfinityCalc
{

    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Увімкнути сучасне відображення елементів Windows
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Запустити головну форму
            Application.Run(new MainForm());
        }
    }
}
