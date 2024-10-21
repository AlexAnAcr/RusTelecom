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
    public partial class Client_Ticket_ChTariff : Form {

        IEnumerable<WebStructs.ViewTimeSlot> timeslots;

        public Client_Ticket_ChTariff() {
            InitializeComponent();

            var phones = DReq.MakeSafeRequest<IEnumerable<WebStructs.ViewSelfPhoneDetails>>("ViewSelfPhonesDetails", Program.LOGIN_TOKEN);
            foreach (var item in phones) {
                var lvi = new ListViewItem(item.number.ToString());
                lvi.SubItems.Add(item.tariff_name);
                lvi.SubItems.Add(item.setup_address);
                lvi.Tag = item;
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

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) {
            listBox2.Items.Clear();
            var now = DateTime.Now;
            foreach (var item in timeslots.Where(e => e.day_of_week == dateTimePicker1.Value.DayOfWeek && (e.slot_start.TimeOfDay > now.TimeOfDay || e.day_of_week != now.DayOfWeek) && !e.disables.Any(x => x.Date == dateTimePicker1.Value.Date)).OrderBy(x => x.slot_start)) {
                listBox2.Items.Add($"{item.slot_start.TimeOfDay:hh\\:mm\\:ss} - {item.slot_end.TimeOfDay:hh\\:mm\\:ss}");
            }
        }

        private void button1_Click(object sender, EventArgs e) {
            if (listView2.SelectedIndices.Count == 1 && listView1.SelectedIndices.Count == 1 && listBox2.SelectedIndex != -1) {
                if ((ushort)listView1.SelectedItems[0].Tag == ((WebStructs.ViewSelfPhoneDetails)listView2.SelectedItems[0].Tag).tariff_id) {
                    MessageBox.Show("Вы уже на этом тарифе!", "Смена тарифа", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                try {
                    var datetime = DateTime.ParseExact(((string)listBox2.SelectedItem).Split('-')[0].TrimEnd(), "HH:mm:ss", null).TimeOfDay;
                    var slot_id = timeslots.Where(e => e.slot_start.TimeOfDay == datetime && e.day_of_week == dateTimePicker1.Value.Date.DayOfWeek).First().time_slot_id;
                    DReq.MakeRequest<DReq.Void, WebStructs.CreateTicket_ChangeTariffData>("CreateTicket_ChangeTariff", new() {
                        number = ((WebStructs.ViewSelfPhoneDetails)listView2.SelectedItems[0].Tag).number,
                        station_number = ((WebStructs.ViewSelfPhoneDetails)listView2.SelectedItems[0].Tag).station_number,
                        target_date = dateTimePicker1.Value.Date,
                        time_slot_id = slot_id,
                        tariff_id = (ushort)listView1.SelectedItems[0].Tag,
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
