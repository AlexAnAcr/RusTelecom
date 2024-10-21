using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;

namespace RusTelecomClient {
    public partial class InitForm : Form {
        public InitForm() {
            this.Font = new Font(Program.RusTelecom_Font, 10, FontStyle.Regular, GraphicsUnit.Point);
            InitializeComponent();
            label_title.Font = new Font(Program.RusTelecom_Font, 20, FontStyle.Bold, GraphicsUnit.Point);
            btn_connect.Font = new Font(Program.RusTelecom_Font, 14, FontStyle.Regular, GraphicsUnit.Point);
            label_tip.Font = tb_url.Font = new Font(Program.RusTelecom_Font, 12, FontStyle.Regular, GraphicsUnit.Point);
        }

        private void btn_connect_Click(object sender, EventArgs e) {
            label_title.ImageAlign = ContentAlignment.MiddleRight;
            if (!Uri.TryCreate(tb_url.Text, UriKind.Absolute, out Uri result) || result.Scheme != Uri.UriSchemeHttp) {
                MessageBox.Show("Не агрись, но ЮРЛ невалидный.\nВведи валидный - чё за траблы?", "Проблем детектед", MessageBoxButtons.OK, MessageBoxIcon.Error);
                label_title.ImageAlign = ContentAlignment.MiddleLeft;
                return;
            }

            DReq.SERVER_URL = tb_url.Text;

            try {
                DReq.MakeRequest<DReq.Void>("GetAvailRoles");
            } catch (Exception ex) {
                if (ex.Message == "BadRequest") {
                    DialogResult = DialogResult.OK;
                    Close();
                } else {
                    MessageBox.Show("Не агрись, но ЮРЛ невалидный.\nВведи валидный - чё за траблы?", "Проблем детектед", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    label_title.ImageAlign = ContentAlignment.MiddleLeft;
                    return;
                }
            }
        }
    }
}
