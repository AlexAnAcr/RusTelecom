using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RusTelecomClient {
    public partial class Staff_TicketsProcess_Pay : Form {
        IEnumerable<WebStructs.ViewTariffDetails> tariffs;

        public Staff_TicketsProcess_Pay(uint cid) {
            InitializeComponent();

            tariffs = DReq.MakeSafeRequest<IEnumerable<WebStructs.ViewTariffDetails>>("ViewTariffsDetails");

            var phones = DReq.MakeSafeRequest<WebStructs.ViewClientProfile, uint> ("ViewClientProfile", cid, Program.LOGIN_TOKEN).phones;
            foreach (var item in phones) {
                var tariff = tariffs.Where(e => e.id == item.tariff_id).First();

                var lvi = new ListViewItem(item.number.ToString());
                lvi.SubItems.Add(tariff.name);
                lvi.SubItems.Add(tariff.amount.ToString());
                lvi.Tag = item;
                listView2.Items.Add(lvi);
            }
        }

        private void button1_Click(object sender, EventArgs e) {
            if (listView2.SelectedIndices.Count == 1) {
                try {
                    DReq.MakeRequest<DReq.Void, ulong>("AccountPayedPhoneNumber", (ulong)listView2.SelectedItems[0].Tag, Program.LOGIN_TOKEN);
                    MessageBox.Show("Фиксация прошла успешно!", "Фиксация оплаты", MessageBoxButtons.OK);
                    Close();
                } catch {
                    MessageBox.Show("При обработке произошла ошибка.", "Ошибка", MessageBoxButtons.OK);
                }
            }
        }
    }
}
