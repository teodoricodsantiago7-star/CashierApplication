using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ItemNameSpace;

namespace ItemNameSpace
{
    class DiscountedItem : Item
    {
        private double item_discount;
        private double discounted_price;
        private double payment_amount;
        private double change;

        public double Item_discount
        {
            get { return item_discount; }
            set { item_discount = value; }
        }
        public double Discounted_price
        {
            get { return discounted_price; }
            set { discounted_price = value; }
        }
        public double Payment_amount
        {
            get { return payment_amount; }
            set { payment_amount = value; }
        }
        public double Change
        {
            get { return change; }
            set { change = value; }
        }

        public DiscountedItem(string name, double price, int quantity, double discount) : base(name, price, quantity)
        {
            item_price = price;
            item_discount = discount;
            item_name = name;
            item_quantity = quantity;
        }
        public override double getTotalPrice()
        {
            double convertedDiscount = item_discount / 100;
            discounted_price = item_price - (item_price * convertedDiscount);
            TotalPrice = discounted_price * item_quantity;
            return TotalPrice;
        }
        public override void setPayment(double amount)
        {
            Payment_amount = amount;
        }
        public double getChange()
        {
            change = Payment_amount - TotalPrice;
            return change;
        }
    }
}
