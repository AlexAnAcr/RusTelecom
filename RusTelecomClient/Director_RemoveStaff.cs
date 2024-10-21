using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace RusTelecomClient {
    public partial class Director_RemoveStaff : Form {
        public Director_RemoveStaff() {
            InitializeComponent();

            var pstaff = DReq.MakeSafeRequest<IEnumerable<WebStructs.ViewStaffData>>("ViewStaff", Program.LOGIN_TOKEN);
            foreach (var item in pstaff) {
                var lvi = new ListViewItem(item.name);
                lvi.SubItems.Add(item.station_number.ToString());
                lvi.SubItems.Add(item.passport.ToString());
                lvi.SubItems.Add(item.inwork_tickets.Count().ToString());
                lvi.Tag = item.id;
                listView2.Items.Add(lvi);
            }
        }

        private void button1_Click(object sender, System.EventArgs e) {
            if (listView2.SelectedIndices.Count == 1) {
                if (MessageBox.Show("Вы уверены, что хотите это сделать?", "Удаление сотрудника", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                try {
                    DReq.MakeRequest<DReq.Void, uint>("RemoveStaff", (uint)listView2.SelectedItems[0].Tag, Program.LOGIN_TOKEN);
                    Close();
                } catch {
                    MessageBox.Show("При обработке произошла ошибка.", "Ошибка", MessageBoxButtons.OK);
                }
            } else {
                MessageBox.Show("Форма заполнена не полностью!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
