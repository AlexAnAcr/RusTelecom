using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace RusTelecomClient {
    public partial class Staff_RemoveDebtNumber : Form {
        public Staff_RemoveDebtNumber() {
            InitializeComponent();

            var now = DateTime.Now;
            var phones = DReq.MakeSafeRequest<IEnumerable<WebStructs.ViewDebtPhone>>("ListDebtPhoneNumbers", Program.LOGIN_TOKEN);
            foreach (var item in phones) {
                ListViewItem lvi = new ListViewItem(item.number.ToString());
                lvi.SubItems.Add(item.last_payed.ToString());
                lvi.SubItems.Add("0000-" + (item.tariff_pay_period.Month - 1).ToString().PadLeft(2, '0') + '-' + (item.tariff_pay_period.Day - 1).ToString().PadLeft(2, '0') + ' ' + item.tariff_pay_period.ToString("HH:mm:ss"));
                lvi.SubItems.Add(((now - item.last_payed) / item.tariff_pay_period.TimeOfDay.Add(TimeSpan.FromDays((item.tariff_pay_period.Month - 1) * 30 + (item.tariff_pay_period.Day - 1)))).ToString());
                lvi.Tag = item.number;
                listView2.Items.Add(lvi);
            }
        }

        private void button1_Click(object sender, EventArgs e) {
            if (listView2.SelectedIndices.Count == 1) {
                try {
                    DReq.MakeRequest<DReq.Void, ulong>("CloseDebtPhoneNumber", (ulong)listView2.SelectedItems[0].Tag, Program.LOGIN_TOKEN);
                    Close();
                } catch {
                    MessageBox.Show("Не удалось удалить выбранный номер.\nПопробуйте позже.", "Ошибка", MessageBoxButtons.OK);
                    return;
                }
            }
        }
    }
}
