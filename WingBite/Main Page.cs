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
    public partial class Main_Page : Form
    {
        public Main_Page()
        {
            InitializeComponent();
        }

        private void lblSalesManagement_Click(object sender, EventArgs e)
        {

        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            Sales_Module sales = new Sales_Module();
            sales.Show();
            this.Hide();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            Menu_or_Product_Module menu = new Menu_or_Product_Module();
            menu.Show();
            this.Hide();
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            Inventory_Tracking inventory = new Inventory_Tracking();
            inventory.Show();
            this.Hide();
        }

        private void btnKitchen_Click(object sender, EventArgs e)
        {
            Kitchen_Process_Management kitchen = new Kitchen_Process_Management();
            kitchen.Show();
            this.Hide();
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            User_Management user = new User_Management();
            user.Show();
            this.Hide();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            Logout logout = new Logout();
            logout.Show();
            this.Hide();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            Sales_Report_Module report = new Sales_Report_Module();
            report.Show();
            this.Hide();
        }
    }
}
