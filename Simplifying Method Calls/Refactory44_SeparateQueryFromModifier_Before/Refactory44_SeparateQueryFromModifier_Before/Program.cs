using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory44_SeparateQueryFromModifier_Before
{
    class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount(100);
            double balance = account.GetBalance(); // Không chỉ xem mà còn bị trừ tiền 😅
            Console.WriteLine($"After query, balance: {balance}");
        }
    }
}
