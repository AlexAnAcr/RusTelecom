using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace RusTelecomClient {
    public partial class Director_RemoveStation : Form {
        public Director_RemoveStation() {
            InitializeComponent();

            var stations = DReq.MakeSafeRequest<IEnumerable<WebStructs.Station>>("ViewStations");
            foreach (var item in stations) {
                ListViewItem lvi = new ListViewItem(item.number.ToString());
                lvi.SubItems.Add(item.address);
                lvi.Tag = item.number;
                listView2.Items.Add(lvi);
            }
        }

        private void button1_Click(object sender, EventArgs e) {
            if (listView2.SelectedIndices.Count == 1) {
                if (MessageBox.Show("Вы уверены, что хотите это сделать?", "Удаление станции", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                try {
                    DReq.MakeRequest<DReq.Void, ushort>("RemoveStation", (ushort)listView2.SelectedItems[0].Tag, Program.LOGIN_TOKEN);
                    Close();
                } catch {
                    MessageBox.Show("При обработке произошла ошибка.\nПроверьте, что на станции не осталось работающих сотрудников.", "Ошибка", MessageBoxButtons.OK);
                }
            } else {
                MessageBox.Show("Форма заполнена не полностью!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
