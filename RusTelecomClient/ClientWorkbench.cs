using System;
using System.Windows.Forms;

namespace RusTelecomClient {
    public partial class ClientWorkbench : Form {
        public ClientWorkbench() {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) {
            new Client_ViewProfile().ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e) {
            new Client_ViewTickets().ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e) {
            new Client_Ticket_RegPhone().ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e) {
            new Client_Ticket_ChTariff().ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e) {
            new Client_Ticket_RmPhone().ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e) {
            new Client_Ticket_Pay().ShowDialog();
        }
    }
}
