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
    public partial class Director_ViewStaff : Form {
        IEnumerable<WebStructs.ViewStaffData> staffdata;


        public Director_ViewStaff() {
            InitializeComponent();

            staffdata = DReq.MakeSafeRequest<IEnumerable<WebStructs.ViewStaffData>>("ViewStaff", Program.LOGIN_TOKEN);

            foreach (var item in staffdata) {
                var lvi = new ListViewItem(item.name);
                lvi.SubItems.Add(item.station_number.ToString());
                lvi.SubItems.Add(item.passport.ToString());
                lvi.SubItems.Add(item.inwork_tickets.Count().ToString());
                lvi.Tag = item.id;
                listView2.Items.Add(lvi);
            }
        }


        private void listView2_SelectedIndexChanged(object sender, EventArgs e) {
            if (listView2.SelectedIndices.Count == 1) {
                var tickets = staffdata.ElementAt(listView2.SelectedIndices[0]).inwork_tickets;
                foreach (var item in tickets) {
                    listBox1.Items.Add(item);
                }
            } else {
                listBox1.Items.Clear();
                panel2.Enabled = false;
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) {
            panel2.Enabled = true;

            var ticket = DReq.MakeSafeRequest<WebStructs.ViewSelfTicketDetails, uint>("ViewStaffTicketDetails", (uint)listBox1.SelectedItem, Program.LOGIN_TOKEN);

            switch (ticket.kind) {
                case WebStructs.ViewSelfTicketDetails.TicketType.NEW_PHONE:
                    textBox2.Text = "Заказ номера";
                    break;
                case WebStructs.ViewSelfTicketDetails.TicketType.CLOSE_PHONE:
                    textBox2.Text = "Снятие номера";
                    break;
                case WebStructs.ViewSelfTicketDetails.TicketType.TARIFF_CHANGE:
                    textBox2.Text = "Смена тарифа";
                    break;
                default:
                    textBox2.Text = "Оплата";
                    break;
            }
            textBox3.Text = ticket.station_address;
            textBox4.Text = ticket.time_start.TimeOfDay.ToString();
            textBox5.Text = ticket.time_end.TimeOfDay.ToString();
        }
    }
}
