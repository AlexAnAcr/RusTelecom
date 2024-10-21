using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace RusTelecomClient {
    public partial class Login : Form {
        public Login() {
            this.Font = new Font(Program.RusTelecom_Font, 10, FontStyle.Regular, GraphicsUnit.Point);
            InitializeComponent();
            timer1.Start();
        }


        private void timer1_Tick(object sender, EventArgs e) {
            if (label_title.ImageAlign == ContentAlignment.MiddleLeft)
                label_title.ImageAlign = ContentAlignment.MiddleRight;
            else
                label_title.ImageAlign = ContentAlignment.MiddleLeft;
        }

        private void button1_Click(object sender, EventArgs e) {
            SHA1CryptoServiceProvider cryptoTransformSHA1 = new SHA1CryptoServiceProvider();

            try {
                Program.LOGIN_TOKEN = DReq.MakeRequest<string, WebStructs.LoginData>("Login", new() { 
                    passport = (ulong)numericUpDown1.Value, 
                    password_sha1_base64 = Convert.ToBase64String(cryptoTransformSHA1.ComputeHash(Encoding.UTF8.GetBytes(textBox1.Text)))
                });
            } catch {
               DialogResult res = MessageBox.Show("Ошибочка!\nХотите зарегистрироваться?", "Проблем детектед", MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Error);
                if (res == DialogResult.Abort) {
                    DialogResult = DialogResult.Cancel;
                    Close();
                } else if (res == DialogResult.Retry) {
                    MessageBox.Show("Хотите зарегистрироваться?", "Повтор", MessageBoxButtons.OK, MessageBoxIcon.Question);
                    Register reg = new Register();
                    reg.ShowDialog();
                    return;
                }
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
