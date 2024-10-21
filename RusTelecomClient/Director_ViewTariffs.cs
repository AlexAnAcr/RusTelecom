using System.Collections.Generic;
using System.Windows.Forms;

namespace RusTelecomClient {
    public partial class Director_ViewTariffs : Form {
        public Director_ViewTariffs() {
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
    }
}
