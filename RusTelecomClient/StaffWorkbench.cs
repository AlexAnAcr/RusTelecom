using System;
using System.Windows.Forms;

namespace RusTelecomClient {
    public partial class StaffWorkbench : Form {
        public StaffWorkbench() {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) {
            new Staff_PendingTickets().ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e) {
            new Staff_RemoveDebtNumber().ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e) {
            new Staff_TicketsProcess().ShowDialog();
        }
    }
}
