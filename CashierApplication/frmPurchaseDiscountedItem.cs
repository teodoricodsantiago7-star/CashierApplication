using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ItemNameSpace;

namespace CashierApplication
{
    public partial class frmPurchaseDiscountedItem : Form
    {
        public frmPurchaseDiscountedItem()
        {
            InitializeComponent();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            String name = txtItem.Text;
            Double price = Convert.ToDouble(txtPrice.Text);
            int quanti = Convert.ToInt32(txtQuantity.Text);
            double disc = Convert.ToDouble(txtDiscount.Text);

            DiscountedItem discountedItem = new DiscountedItem(name, price, quanti, disc);

            lblAmount.Text = discountedItem.getTotalPrice().ToString();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            String name = txtItem.Text;
            Double price = Convert.ToDouble(txtPrice.Text);
            int quanti = Convert.ToInt32(txtQuantity.Text);
            double disc = Convert.ToDouble(txtDiscount.Text);

            DiscountedItem discountedItem = new DiscountedItem(name, price, quanti, disc);

            lblAmount.Text = discountedItem.getTotalPrice().ToString();

            discountedItem.setPayment(Convert.ToDouble(txtPaymentReceive.Text));
            lblChange.Text = discountedItem.getChange().ToString();
        }
    }
}
