using System;
using System.Windows.Forms;

namespace RusTelecomClient {
    public partial class Director_AddStation : Form {
        public Director_AddStation() {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) {
            if (textBox2.Text != "") {
                try {
                    DReq.MakeRequest<DReq.Void, WebStructs.Station>("AddStation", new() {
                        number = (ushort)numericUpDown1.Value,
                        address = textBox2.Text,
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
