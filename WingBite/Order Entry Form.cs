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
    public partial class Order_Entry_Form : Form
    {
        public Order_Entry_Form()
        {
            InitializeComponent();
        }

        private void lblSalesOrderForm_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Sales_Module sales = new Sales_Module();
            sales.Show();
            this.Hide();
        }
    }
}
