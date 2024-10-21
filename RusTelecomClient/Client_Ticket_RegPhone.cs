using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace RusTelecomClient {
    public partial class Client_Ticket_RegPhone : Form {

        Dictionary<ushort, List<ulong>> avail_numbers = new();

        IEnumerable<WebStructs.ViewTimeSlot> timeslots;

        public Client_Ticket_RegPhone() {
            InitializeComponent();

            var stations = DReq.MakeSafeRequest<IEnumerable<WebStructs.Station>>("ViewStations");
            foreach (var item in stations) {
                ListViewItem lvi = new ListViewItem(item.number.ToString());
                lvi.SubItems.Add(item.address);
                lvi.Tag = item.number;
                listView2.Items.Add(lvi);
            }

            var tariffs = DReq.MakeSafeRequest<IEnumerable<WebStructs.ViewTariffDetails>>("ViewTariffsDetails");
            foreach (var item in tariffs) {
                ListViewItem lvi = new ListViewItem(item.name.ToString());
                lvi.SubItems.Add(item.amount.ToString());
                lvi.SubItems.Add("0000-" + (item.pay_period.Month - 1).ToString().PadLeft(2, '0') + '-' + (item.pay_period.Day - 1).ToString().PadLeft(2, '0') + ' ' + item.pay_period.ToString("HH:mm:ss"));
                lvi.SubItems.Add(item.description);
                lvi.Tag = item.id;
                listView1.Items.Add(lvi);
            }

            timeslots = DReq.MakeSafeRequest<IEnumerable<WebStructs.ViewTimeSlot>>("ViewTimeSlots");

            var now = DateTime.Now;
            dateTimePicker1.Value = now;
            dateTimePicker1.MinDate = now;
            dateTimePicker1.MaxDate = now.AddDays(6);
        }

        private void button1_Click(object sender, EventArgs e) {
            if (listView2.SelectedIndices.Count == 1 && listView1.SelectedIndices.Count == 1 && listBox1.SelectedIndex != -1 && listBox2.SelectedIndex != -1 && textBox1.Text != "") {
                try {
                    var datetime = DateTime.ParseExact(((string)listBox2.SelectedItem).Split('-')[0].TrimEnd(), "HH:mm:ss", null).TimeOfDay;
                    var slot_id = timeslots.Where(e => e.slot_start.TimeOfDay == datetime && e.day_of_week == dateTimePicker1.Value.Date.DayOfWeek).First().time_slot_id;
                    DReq.MakeRequest<DReq.Void, WebStructs.CreateTicket_PhoneAddData>("CreateTicket_AddPhone", new() {
                        number = (ulong)listBox1.SelectedItem,
                        station_number = (ushort)listView2.SelectedItems[0].Tag,
                        setup_address = textBox1.Text,
                        target_date = dateTimePicker1.Value.Date,
                        time_slot_id = slot_id,
                        tariff_id = (ushort)listView1.SelectedItems[0].Tag
                    }, Program.LOGIN_TOKEN);
                    Close();
                } catch {
                    MessageBox.Show("При обработке формы произошла ошибка.", "Ошибка", MessageBoxButtons.OK);
                }
            } else {
                MessageBox.Show("Форма заполнена не полностью!","Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) {
            listBox2.Items.Clear();
            var now = DateTime.Now;
            foreach (var item in timeslots.Where(e => e.day_of_week == dateTimePicker1.Value.DayOfWeek && (e.slot_start.TimeOfDay > now.TimeOfDay || e.day_of_week != now.DayOfWeek) && !e.disables.Any(x => x.Date == dateTimePicker1.Value.Date)).OrderBy(x => x.slot_start)) {
                listBox2.Items.Add($"{item.slot_start.TimeOfDay:hh\\:mm\\:ss} - {item.slot_end.TimeOfDay:hh\\:mm\\:ss}");
            }
        }

        List<int> prew_selected = new();
        private void listView2_SelectedIndexChanged(object sender, EventArgs e) {
            if (listView2.SelectedIndices.Count == 1) {
                listBox1.Items.Clear();
                var numbers = DReq.MakeSafeRequest<IEnumerable<ulong>, ushort>("GetSomeNumbers", (ushort)listView2.SelectedItems[0].Tag, Program.LOGIN_TOKEN);
                foreach (var item in numbers) {
                    listBox1.Items.Add(item);
                }
                List<ulong> numlist;
                if (avail_numbers.ContainsKey((ushort)listView2.SelectedItems[0].Tag)) {
                    numlist = avail_numbers[(ushort)listView2.SelectedItems[0].Tag];
                } else {
                    numlist = new();
                    avail_numbers.Add((ushort)listView2.SelectedItems[0].Tag, numlist);
                }
                foreach (var item in numbers) {
                    numlist.Add(item);
                }
                foreach (var item in avail_numbers[(ushort)listView2.SelectedItems[0].Tag]) {
                    listBox1.Items.Add(item);
                }
            }
        }
    }
}
