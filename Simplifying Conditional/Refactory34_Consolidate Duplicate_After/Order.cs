using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Real34_Consolidate_Duplicate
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
            }
            else
            {
                total = Price * 0.98;
            }

            Send(); // đoạn trùng lặp được dời ra ngoài
            Console.WriteLine($"Tổng tiền: {total:F2}");
        }

        private void Send()
        {
            Console.WriteLine("Đã gửi đơn hàng.");
        }
    }
}
