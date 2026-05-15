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
        decimal subtotal = 0;

        private void LoadWings()
        {
            dgvMenuItems.Rows.Clear();

            dgvMenuItems.Rows.Add(1001, "Classic Wings", 120);
            dgvMenuItems.Rows.Add(1002, "Buffalo Wings", 135);
            dgvMenuItems.Rows.Add(1003, "Garlic Parmesan Wings", 140);
        }

        private void LoadRicePlatter()
        {
            dgvMenuItems.Rows.Clear();

            dgvMenuItems.Rows.Add(2001, "Chicken Rice Meal", 99);
            dgvMenuItems.Rows.Add(2002, "Pork BBQ Rice", 110);
            dgvMenuItems.Rows.Add(2003, "Sisig Rice", 125);
        }

        private void LoadDrinks()
        {
            dgvMenuItems.Rows.Clear();

            dgvMenuItems.Rows.Add(3001, "Coke", 35);
            dgvMenuItems.Rows.Add(3002, "Royal", 35);
            dgvMenuItems.Rows.Add(3003, "Milktea", 85);
        }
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

        private void Order_Entry_Form_Load(object sender, EventArgs e)
        {
            cmbOrderType.Items.Add("Dine In");
            cmbOrderType.Items.Add("Take Out");

            cmbOrderType.SelectedIndex = 0;
        }

        private void rbWings_CheckedChanged(object sender, EventArgs e)
        {
            if (rbWings.Checked)
            {
                LoadWings();
            }
        }

        private void rbRicePlatter_CheckedChanged(object sender, EventArgs e)
        {
            if (rbRicePlatter.Checked)
            {
                LoadRicePlatter();
            }
        }

        private void rbDrinks_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDrinks.Checked)
            {
                LoadDrinks();
            }
        }

        private void btnAddToOrder_Click(object sender, EventArgs e)
        {
            if (dgvMenuItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a menu item.");
                return;
            }

            int quantity;

            if (!int.TryParse(txtQuantity.Text, out quantity))
            {
                MessageBox.Show("Invalid quantity.");
                return;
            }

            DataGridViewRow row = dgvMenuItems.SelectedRows[0];

            int productID = Convert.ToInt32(row.Cells[0].Value);

            string productName = row.Cells[1].Value.ToString();

            decimal price = Convert.ToDecimal(row.Cells[2].Value);

            decimal total = quantity * price;

            dgvCurrentOrder.Rows.Add(
                productName,
                price,
                quantity,
                total
            );

            subtotal += total;

            lblSubtotal.Text = "₱ " + subtotal.ToString("0.00");

            txtQuantity.Clear();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvCurrentOrder.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an item to remove.");
                return;
            }

            DataGridViewRow row = dgvCurrentOrder.SelectedRows[0];

            decimal itemTotal = Convert.ToDecimal(row.Cells[3].Value);

            subtotal -= itemTotal;

            lblSubtotal.Text = "₱ " + subtotal.ToString("0.00");

            dgvCurrentOrder.Rows.Remove(row);
        }

        private void btnClearOrder_Click(object sender, EventArgs e)
        {
            dgvCurrentOrder.Rows.Clear();

            subtotal = 0;

            lblSubtotal.Text = "₱ 0.00";
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (dgvCurrentOrder.Rows.Count == 0)
            {
                MessageBox.Show("No items in cart.");
                return;
            }
            
            if (string.IsNullOrWhiteSpace(txtOrderNumber.Text))
            {
                MessageBox.Show("Enter order number.");
                return;
            }

            if (cmbOrderType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an order type.");
                return;
            }

            string orderType = cmbOrderType.SelectedItem.ToString();

            PaymentForm frm = new PaymentForm(
            txtOrderNumber.Text,
            subtotal
     );

            frm.ShowDialog();
        }
    }
}
