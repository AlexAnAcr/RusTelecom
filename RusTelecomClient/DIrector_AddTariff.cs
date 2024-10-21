using System;
using System.Windows.Forms;

namespace RusTelecomClient {
    public partial class DIrector_AddTariff : Form {
        public DIrector_AddTariff() {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) {
            if (textBox2.Text != "" && textBox1.Text != "") {
                try {
                    DReq.MakeRequest<DReq.Void, WebStructs.CreateTariff>("AddTariff", new() {
                        name = textBox2.Text,
                        amount = numericUpDown1.Value,
                        pay_period = new DateTime(2000, (int)numericUpDown2.Value + 1, (int)numericUpDown3.Value + 1, (int)numericUpDown4.Value, (int)numericUpDown5.Value, (int)numericUpDown6.Value),
                        description = textBox1.Text
                    }, Program.LOGIN_TOKEN);
                    Close();
                } catch {
                    MessageBox.Show("При обработке формы произошла ошибка.", "Ошибка", MessageBoxButtons.OK);
                }
            } else {
                MessageBox.Show("Форма заполнена не полностью!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
