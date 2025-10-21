using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory44_SeparateQueryFromModifier_After
{
    class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount(100);

            // Giờ có thể gọi riêng từng hành động
            Console.WriteLine($"Balance before fee: {account.GetBalance()}");

            account.DeductInquiryFee();

            Console.WriteLine($"Balance after fee: {account.GetBalance()}");
        }
    }
}
