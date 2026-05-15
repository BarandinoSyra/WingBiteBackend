using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WingBite
{
    public partial class Order_status_and_Order_dispatch : Form
    {
        public Order_status_and_Order_dispatch()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Kitchen_Process_Management kitchenProcess = new Kitchen_Process_Management();
            kitchenProcess.Show();
            this.Hide();
        }
    }
}
