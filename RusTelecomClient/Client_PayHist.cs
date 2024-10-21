using System.Collections.Generic;
using System.Windows.Forms;

namespace RusTelecomClient {
    public partial class Client_PayHist : Form {
        public Client_PayHist(ulong number) {
            InitializeComponent();

            textBox1.Text = number.ToString();

            var pdata = DReq.MakeSafeRequest<IEnumerable<WebStructs.ViewClientProfile_Pays>, ulong>("ViewSelfPays" , number, Program.LOGIN_TOKEN);

            foreach (var item in pdata) {
                ListViewItem lvi = new ListViewItem(item.paytime.ToString());
                lvi.SubItems.Add(item.amount.ToString());
                lvi.SubItems.Add(item.tariff_name ?? "");
                listView1.Items.Add(lvi);
            }
        }
    }
}
