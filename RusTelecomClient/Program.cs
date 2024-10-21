using System;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Drawing.Text;

namespace RusTelecomClient {
    static class Program {

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() {
            LoadCustomFont();
            Application.SetHighDpiMode(HighDpiMode.DpiUnaware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(true);
            {
                var form = new InitForm();
                Application.Run(form);
                if (form.DialogResult != DialogResult.OK)
                    return;
            }
            
            {
                var form = new Login();
                Application.Run(form);
                if (form.DialogResult != DialogResult.OK)
                    return;
            }

            WebStructs.ViewAvailRoles roles = DReq.MakeSafeRequest<WebStructs.ViewAvailRoles>("GetAvailRoles", LOGIN_TOKEN);
            if (roles.client && roles.staff || roles.staff && roles.director || roles.client && roles.director) {
                var form = new SelectRole(roles);
                Application.Run(form);
                if (form.DialogResult != DialogResult.OK)
                    return;
            }

            if (roles.client) {
                Application.Run(new ClientWorkbench());
            } else if (roles.staff) {
                Application.Run(new StaffWorkbench());
            } else if (roles.director) {
                Application.Run(new DirectorWorkbench());
            }
        }

        internal static string LOGIN_TOKEN;

        internal static FontFamily RusTelecom_Font { get { return RusTelecom_Font_; } }
        static FontFamily RusTelecom_Font_;

        private static void LoadCustomFont() {
            PrivateFontCollection private_fonts = new();
            {
                MemoryStream fontStream = new MemoryStream(AppResources.RusTelecom); //Name = "Rostelecom Basis"
                IntPtr data = Marshal.AllocCoTaskMem((int)fontStream.Length);
                byte[] fontdata = new byte[fontStream.Length];
                fontStream.Read(fontdata, 0, (int)fontStream.Length);
                Marshal.Copy(fontdata, 0, data, (int)fontStream.Length);
                private_fonts.AddMemoryFont(data, (int)fontStream.Length);
                fontStream.Close();
                Marshal.FreeCoTaskMem(data);
            }
            {
                MemoryStream fontStream = new MemoryStream(AppResources.RusTelecom_Bold); //Name = "Rostelecom Basis"
                IntPtr data = Marshal.AllocCoTaskMem((int)fontStream.Length);
                byte[] fontdata = new byte[fontStream.Length];
                fontStream.Read(fontdata, 0, (int)fontStream.Length);
                Marshal.Copy(fontdata, 0, data, (int)fontStream.Length);
                private_fonts.AddMemoryFont(data, (int)fontStream.Length);
                fontStream.Close();
                Marshal.FreeCoTaskMem(data);
            }
            RusTelecom_Font_ = new FontFamily("Rostelecom Basis", private_fonts);
        }

    }
}
