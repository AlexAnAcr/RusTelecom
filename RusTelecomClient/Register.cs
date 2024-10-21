using System;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace RusTelecomClient {
    public partial class Register : Form {
        public Register() {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) {
            if (textBox1.Text != "" && textBox2.Text != "") {
                SHA1CryptoServiceProvider cryptoTransformSHA1 = new SHA1CryptoServiceProvider();

                try {
                    DReq.MakeRequest<DReq.Void, WebStructs.RegisterClientData>("Register", new() {
                        passport = (ulong)numericUpDown1.Value,
                        password_sha1_base64 = Convert.ToBase64String(cryptoTransformSHA1.ComputeHash(Encoding.UTF8.GetBytes(textBox1.Text))),
                        name = textBox2.Text
                    });
                } catch {
                    MessageBox.Show("Ошибочка!", "Проблем детектед", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Close();
            } else {
                MessageBox.Show("Форма заполнена не полностью!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            
        }
    }
}
