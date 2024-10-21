using System.Collections.Generic;
using System.Windows.Forms;

namespace RusTelecomClient {
    public partial class Client_ViewTickets : Form {

        public Client_ViewTickets() {
            InitializeComponent();

            var pdata = DReq.MakeSafeRequest<IEnumerable<WebStructs.ViewSelfTicketDetails>>("ViewSelfTicketsDetails", Program.LOGIN_TOKEN);

            foreach (var item in pdata) {
                ListViewItem lvi;
                switch (item.kind) {
                    case WebStructs.ViewSelfTicketDetails.TicketType.NEW_PHONE:
                        lvi = new ListViewItem("Заказ номера");
                        break;
                    case WebStructs.ViewSelfTicketDetails.TicketType.CLOSE_PHONE:
                        lvi = new ListViewItem("Снятие номера");
                        break;
                    case WebStructs.ViewSelfTicketDetails.TicketType.TARIFF_CHANGE:
                        lvi = new ListViewItem("Смена тарифа");
                        break;
                    default:
                        lvi = new ListViewItem("Оплата");
                        break;
                }
                lvi.SubItems.Add(item.time_start.ToString());
                lvi.SubItems.Add((item.time_end - item.time_start).ToString());
                lvi.SubItems.Add(item.station_address);
                lvi.SubItems.Add(item.worker_name ?? "");

                switch (item.kind) {
                    case WebStructs.ViewSelfTicketDetails.TicketType.NEW_PHONE: {
                        var reginfo = DReq.JustDeserialize<WebStructs.ViewSelfTicketDetails.RegPhone>(item.more_info);
                        lvi.SubItems.Add("Новый номер: " + reginfo.number + "; Адрес установки: " + reginfo.setup_address);
                    }
                    break;
                    case WebStructs.ViewSelfTicketDetails.TicketType.CLOSE_PHONE:
                        lvi.SubItems.Add("Закрытие номера: " + DReq.JustDeserialize<ulong>(item.more_info));
                    break;
                    case WebStructs.ViewSelfTicketDetails.TicketType.TARIFF_CHANGE: {
                        var reginfo = DReq.JustDeserialize<WebStructs.ViewSelfTicketDetails.ChTariffData>(item.more_info);
                        var tariff = DReq.MakeSafeRequest<WebStructs.ViewTariffDetails, ushort>("ViewTariffDetails", reginfo.tariff_id);
                        lvi.SubItems.Add("Новый тариф: " + tariff.name + "; Для номера: " + reginfo.number + "; Период оплаты: 0000-" + (tariff.pay_period.Month - 1).ToString().PadLeft(2, '0') + '-' + (tariff.pay_period.Day - 1).ToString().PadLeft(2, '0') + ' ' + tariff.pay_period.ToString("HH:mm:ss") + "; Сумма: " + tariff.amount);
                    }
                    break;
                }

                listView1.Items.Add(lvi);
            }
        }
    }
}
