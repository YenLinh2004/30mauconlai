using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory34_Consolidate_Duplicate
{
    public class Order
    {
        public double Price { get; set; }
        public bool IsSpecialDeal { get; set; }

        public Order(double price, bool isSpecialDeal)
        {
            Price = price;
            IsSpecialDeal = isSpecialDeal;
        }
        public void ProcessOrder()
        {
            double total;

            if (IsSpecialDeal)
            {
                total = Price * 0.95;
                Send();
            }
            else
            {
                total = Price * 0.98;
                Send();
            }

            Console.WriteLine($"Tổng tiền: {total:F2}");
        }
        private void Send()
        {
            Console.WriteLine("Đã gửi đơn hàng.");
        }
    }
}
