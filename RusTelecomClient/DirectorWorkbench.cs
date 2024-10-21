using System;
using System.Windows.Forms;

namespace RusTelecomClient {
    public partial class DirectorWorkbench : Form {
        public DirectorWorkbench() {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) {
            new Director_AddStaff().ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e) {
            new Director_ViewStaff().ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e) {
            new Director_RemoveStaff().ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e) {
            new Director_AddStation().ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e) {
            new Director_RemoveStation().ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e) {
            new DIrector_AddTariff().ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e) {
            new Director_ViewTariffs().ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e) {
            new Director_RemoveTariff().ShowDialog();
        }
    }
}
