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
    public partial class Kitchen_Process_Management : Form
    {
        public Kitchen_Process_Management()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
        Main_Page mainPage = new Main_Page();
        mainPage.Show();
        this.Hide();
        }

        private void btnKitchenQueue_Click(object sender, EventArgs e)
        {
            Kitchen_Queue_Display kitchenQueue = new Kitchen_Queue_Display();
            kitchenQueue.Show();
            this.Hide();
        }

        private void btnOrderStatusDispatch_Click(object sender, EventArgs e)
        {
            Order_status_and_Order_dispatch orderStatus = new Order_status_and_Order_dispatch();
            orderStatus.Show();
            this.Hide();
        }
    }
}
