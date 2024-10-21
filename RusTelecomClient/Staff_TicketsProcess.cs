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
    public partial class Staff_TicketsProcess : Form {
        public Staff_TicketsProcess() {
            InitializeComponent();

            UpdateLV();
        }

        private void UpdateLV() {
            listView1.Items.Clear();

            var pdata = DReq.MakeSafeRequest<IEnumerable<WebStructs.ViewStaffsTicket>>("ListTakenTickets", Program.LOGIN_TOKEN);

            foreach (var item in pdata) {
                ListViewItem lvi;
                switch (item.kind) {
                    case WebStructs.ViewStaffsTicket.TicketType.NEW_PHONE:
                        lvi = new ListViewItem("Заказ номера");
                        break;
                    case WebStructs.ViewStaffsTicket.TicketType.CLOSE_PHONE:
                        lvi = new ListViewItem("Снятие номера");
                        break;
                    case WebStructs.ViewStaffsTicket.TicketType.TARIFF_CHANGE:
                        lvi = new ListViewItem("Смена тарифа");
                        break;
                    default:
                        lvi = new ListViewItem("Оплата");
                        break;
                }
                lvi.SubItems.Add(item.time_start.ToString());
                lvi.SubItems.Add((item.time_end - item.time_start).ToString());

                switch (item.kind) {
                    case WebStructs.ViewStaffsTicket.TicketType.NEW_PHONE: {
                        var reginfo = DReq.JustDeserialize<WebStructs.ViewSelfTicketDetails.RegPhone>(item.more_info);
                        lvi.SubItems.Add("Новый номер: " + reginfo.number + "; Адрес установки: " + reginfo.setup_address);
                    }
                    break;
                    case WebStructs.ViewStaffsTicket.TicketType.CLOSE_PHONE:
                        lvi.SubItems.Add("Закрытие номера: " + DReq.JustDeserialize<ulong>(item.more_info));
                        break;
                    case WebStructs.ViewStaffsTicket.TicketType.TARIFF_CHANGE: {
                        var reginfo = DReq.JustDeserialize<WebStructs.ViewSelfTicketDetails.ChTariffData>(item.more_info);
                        var tariff = DReq.MakeSafeRequest<WebStructs.ViewTariffDetails, ushort>("ViewTariffDetails", reginfo.tariff_id);
                        lvi.SubItems.Add("Новый тариф: " + tariff.name + "; Для номера: " + reginfo.number + "; Период оплаты: 0000-" + (tariff.pay_period.Month - 1).ToString().PadLeft(2, '0') + '-' + (tariff.pay_period.Day - 1).ToString().PadLeft(2, '0') + ' ' + tariff.pay_period.ToString("HH:mm:ss") + "; Сумма: " + tariff.amount);
                    }
                    break;
                }
                lvi.Tag = item;
                listView1.Items.Add(lvi);
            }
        }

        private void button2_Click(object sender, EventArgs e) {
            if (listView1.SelectedIndices.Count == 1) {
                try {
                    DReq.MakeRequest<DReq.Void, uint>("CancelTakenTicket", ((WebStructs.ViewStaffsTicket)listView1.SelectedItems[0].Tag).id, Program.LOGIN_TOKEN);
                } catch {
                    MessageBox.Show("Обработка не может быть завершена таким образом.", "Ошибка", MessageBoxButtons.OK);
                    UpdateLV();
                    return;
                }
                MessageBox.Show("Обработка завершена.", "Заявка", MessageBoxButtons.OK);
                UpdateLV();
            }
        }

        private void button1_Click(object sender, EventArgs e) {
            if (listView1.SelectedIndices.Count == 1) {
                try {
                    DReq.MakeRequest<DReq.Void, uint>("DoneTakenTicket", ((WebStructs.ViewStaffsTicket)listView1.SelectedItems[0].Tag).id, Program.LOGIN_TOKEN);
                } catch {
                    MessageBox.Show("Не удалось обработать заявку.\nПопробуйте немного позже.", "Ошибка", MessageBoxButtons.OK);
                    UpdateLV();
                    return;
                }
                MessageBox.Show("Обработка завершена.", "Заявка", MessageBoxButtons.OK);
                UpdateLV();
            }
        }

        private void button3_Click(object sender, EventArgs e) {
            if (listView1.SelectedIndices.Count == 1) {
                new Staff_TicketsProcess_Pay(((WebStructs.ViewStaffsTicket)listView1.SelectedItems[0].Tag).client_id).ShowDialog();
            }
        }
    }
}
