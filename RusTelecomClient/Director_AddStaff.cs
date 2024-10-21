using System.Collections.Generic;
using System.Windows.Forms;
using System.Security.Cryptography;
using System;
using System.Text;

namespace RusTelecomClient {
    public partial class Director_AddStaff : Form {
        public Director_AddStaff() {
            InitializeComponent();

            var stations = DReq.MakeSafeRequest<IEnumerable<WebStructs.Station>>("ViewStations");
            foreach (var item in stations) {
                ListViewItem lvi = new ListViewItem(item.number.ToString());
                lvi.SubItems.Add(item.address);
                lvi.Tag = item.number;
                listView2.Items.Add(lvi);
            }
        }

        private void button1_Click(object sender, EventArgs e) {
            if (listView2.SelectedIndices.Count == 1 && textBox1.Text != "" && textBox2.Text != "") {
                try {
                    SHA1CryptoServiceProvider cryptoTransformSHA1 = new SHA1CryptoServiceProvider();

                    DReq.MakeRequest<DReq.Void, WebStructs.RegisterStaffData>("AddStaff", new() {
                        passport = (ulong)numericUpDown1.Value,
                        password_sha1_base64 = Convert.ToBase64String(cryptoTransformSHA1.ComputeHash(Encoding.UTF8.GetBytes(textBox1.Text))),
                        name = textBox2.Text,
                        station_number = (ushort)(listView2.SelectedItems[0].Tag)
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
