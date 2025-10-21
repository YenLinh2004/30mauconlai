using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory42_RemoveParameter_After
{
    class Order
    {
        private double itemPrice;
        private double taxRate;

        public Order(double itemPrice, double taxRate)
        {
            this.itemPrice = itemPrice;
            this.taxRate = taxRate;
        }

        // Đã loại bỏ tham số không cần thiết
        public double CalculateTotal()
        {
            return itemPrice + (itemPrice * taxRate);
        }

    }
}
