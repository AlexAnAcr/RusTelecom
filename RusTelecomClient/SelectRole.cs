using System;
using System.Windows.Forms;

namespace RusTelecomClient {
    public partial class SelectRole : Form {
        WebStructs.ViewAvailRoles roles;

        public SelectRole(WebStructs.ViewAvailRoles roles) {
            InitializeComponent();

            this.roles = roles;
            if (!roles.client) {
                button1.Enabled = false;
            }  

            if (!roles.staff) {
                button2.Enabled = false;
            }  
            
            if (!roles.director) {
                button3.Enabled = false;
            }
        }

        private void button1_Click(object sender, EventArgs e) {
            roles.staff = roles.director = false;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void button2_Click(object sender, EventArgs e) {
            roles.client = roles.director = false;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void button3_Click(object sender, EventArgs e) {
            roles.staff = roles.client = false;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
