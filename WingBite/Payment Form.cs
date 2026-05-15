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
    public partial class PaymentForm : Form
    {
        decimal totalAmount;
        string orderNumber;

        public PaymentForm()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Sales_Module sales = new Sales_Module();
            sales.Show();
            this.Hide();
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {

        }

        public PaymentForm(string orderNo, decimal total)
        {
            InitializeComponent();

            orderNumber = orderNo;
            totalAmount = total;

            lblOrderNumResult.Text = orderNumber;

            lblTotalAmountResult.Text = "₱ " + totalAmount.ToString("0.00");
        }
    }
}
