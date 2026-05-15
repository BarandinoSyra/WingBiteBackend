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
    public partial class Sales_Module : Form
    {
        public Sales_Module()
        {
            InitializeComponent();
        }

        private void btnOrderEntry_Click(object sender, EventArgs e)
        {
            Order_Entry_Form orderEntry = new Order_Entry_Form();
            orderEntry.Show();
            this.Hide();
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            Payment_Form payment = new Payment_Form();
            payment.Show();
            this.Hide();
        }

        private void btnTransactionHistory_Click(object sender, EventArgs e)
        {
            Transaction_Record transaction_Record = new Transaction_Record();
            transaction_Record.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Main_Page main = new Main_Page();
            main.Show();
            this.Hide();
        }
    }
}
