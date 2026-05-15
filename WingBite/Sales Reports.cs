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
    public partial class Sales_Reports : Form
    {
        public Sales_Reports()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Sales_Report_Module sales_Report_Module = new Sales_Report_Module();
            sales_Report_Module.Show();
            this.Hide();
        }
    }
}
