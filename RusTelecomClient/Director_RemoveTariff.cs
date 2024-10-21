using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace RusTelecomClient {
    public partial class Director_RemoveTariff : Form {
        public Director_RemoveTariff() {
            InitializeComponent();

            var tariffs = DReq.MakeSafeRequest<IEnumerable<WebStructs.ViewTariffsExtraDetails>>("ViewTariffsExtraDetails", Program.LOGIN_TOKEN);
            foreach (var item in tariffs) {
                ListViewItem lvi = new ListViewItem(item.name);
                lvi.SubItems.Add(item.amount.ToString());
                lvi.SubItems.Add("0000-" + (item.pay_period.Month - 1).ToString().PadLeft(2, '0') + '-' + (item.pay_period.Day - 1).ToString().PadLeft(2, '0') + ' ' + item.pay_period.ToString("HH:mm:ss"));
                lvi.SubItems.Add(item.phones_count.ToString());
                lvi.SubItems.Add(item.clients_count.ToString());
                lvi.SubItems.Add(item.description);
                lvi.Tag = item.id;
                listView1.Items.Add(lvi);
            }
        }

        private void button1_Click(object sender, EventArgs e) {
            if (listView1.SelectedIndices.Count == 1) {
                if (MessageBox.Show("Вы уверены, что хотите это сделать?", "Удаление тарифа", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                try {
                    DReq.MakeRequest<DReq.Void, ushort>("RemoveTariff", (ushort)listView1.SelectedItems[0].Tag, Program.LOGIN_TOKEN);
                    Close();
                } catch {
                    MessageBox.Show("При обработке произошла ошибка.\nУбедитесь, что у тарифа нет пользователей.", "Ошибка", MessageBoxButtons.OK);
                }
            } else {
                MessageBox.Show("Форма заполнена не полностью!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
