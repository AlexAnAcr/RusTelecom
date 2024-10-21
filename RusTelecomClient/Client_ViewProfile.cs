using System;
using System.Linq;
using System.Windows.Forms;

namespace RusTelecomClient {
    public partial class Client_ViewProfile : Form {
        WebStructs.ViewClientSelfProfile pdata;

        public Client_ViewProfile() {
            InitializeComponent();

            pdata = DReq.MakeSafeRequest<WebStructs.ViewClientSelfProfile>("ViewSelfProfile", Program.LOGIN_TOKEN);

            textBox1.Text = pdata.name;
            textBox2.Text = pdata.passport.ToString();
            textBox3.Text = pdata.register_time.ToString();

            foreach (var item in pdata.phones) {
                var lvi = new ListViewItem(item.number.ToString());
                lvi.SubItems.Add(item.tariff_name);
                lvi.SubItems.Add(item.setup_address);
                listView1.Items.Add(lvi);
            }
            foreach (var item in pdata.tickets) {
                ListViewItem lvi;
                switch (item.kind) {
                    case WebStructs.ViewClientSelfProfile.Ticket.TicketType.NEW_PHONE:
                        lvi = new ListViewItem("Заказ номера");
                        break;
                    case WebStructs.ViewClientSelfProfile.Ticket.TicketType.CLOSE_PHONE:
                        lvi = new ListViewItem("Снятие номера");
                        break;
                    case WebStructs.ViewClientSelfProfile.Ticket.TicketType.TARIFF_CHANGE:
                        lvi = new ListViewItem("Смена тарифа");
                        break;
                    default:
                        lvi = new ListViewItem("Оплата");
                        break;
                }
                lvi.SubItems.Add(item.time_start.ToString());
                lvi.SubItems.Add((item.time_end - item.time_start).ToString());
                listView2.Items.Add(lvi);
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e) {
            if (listView1.SelectedIndices.Count == 1) {
                var phonedata = DReq.MakeSafeRequest<WebStructs.ViewSelfPhoneDetails, ulong>("ViewSelfPhoneDetails", pdata.phones.ElementAt(listView1.SelectedIndices[0]).number, Program.LOGIN_TOKEN);
                textBox4.Text = phonedata.station_number.ToString();
                textBox5.Text = phonedata.station_address.ToString();
                panel2.Enabled = true;
            } else {
                panel2.Enabled = false;
            }
        }

        private void button1_Click(object sender, EventArgs e) {
            Hide();
            new Client_PayHist(pdata.phones.ElementAt(listView1.SelectedIndices[0]).number).ShowDialog();
            Show();
        }
    }
}
