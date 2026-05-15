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
    public partial class UpdateProduct : Form
    {
        public UpdateProduct()
        {
            InitializeComponent();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateProductDetails updateProductDetails = new UpdateProductDetails();
            updateProductDetails.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Menu_or_Product_Module menuModule = new Menu_or_Product_Module();
            menuModule.Show();
            this.Hide();
        }
    }
}
