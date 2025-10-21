using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory42_RemoveParameter_Before
{
    public class Order
    {
        private double itemPrice;
        private double taxRate;

        public Order(double itemPrice, double taxRate)
        {
            this.itemPrice = itemPrice;
            this.taxRate = taxRate;
        }

        // Có tham số không cần thiết
        public double CalculateTotal(double taxRate)
        {
            return itemPrice + (itemPrice * taxRate);
        }
    }
}
