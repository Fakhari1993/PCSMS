using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PCSMS
{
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
            string Culture = "fa-IR";
            Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(Culture);
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(new System.Globalization.CultureInfo(Culture));
            //Application.Run(new Frm_Periority());

            Application.Run(new Frm_Main("شرکت مهندسی پارسینا پردازان آریا",
                    "admin", "1400", 1, true, false, "Data Source=.;Initial Catalog=PCSMS_1;Integrated Security=True;"));
            /*Persist Security Info=True;/*User Id=sa;Password=Pars@63*/
        }
    }
}
