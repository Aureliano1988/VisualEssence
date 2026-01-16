using System;
using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Net;
using System.IO;

namespace Essence_graphics
{
    static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Main_Form Main = new Main_Form();

            CultureInfo cultureInfo = (CultureInfo)Application.CurrentCulture.Clone();
            cultureInfo.NumberFormat.NumberDecimalSeparator = ".";
            cultureInfo.NumberFormat.NumberGroupSeparator = "";
            Application.CurrentCulture = cultureInfo;

            Application.Run(Main);
        }
    }
}
