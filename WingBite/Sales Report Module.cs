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
    public partial class Sales_Report_Module : Form
    {
        public Sales_Report_Module()
        {
            InitializeComponent();
        }

        private void btnDetail_Click(object sender, EventArgs e)
        {
            Report_Detail report_Detail = new Report_Detail();
            report_Detail.Show();
            this.Hide();
        }

        private void btnAccessReports_Click(object sender, EventArgs e)
        {
            Sales_Reports sales_Reports = new Sales_Reports();
            sales_Reports.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Main_Page main_Page = new Main_Page();
            main_Page.Show();
            this.Hide();
        }
    }
}
