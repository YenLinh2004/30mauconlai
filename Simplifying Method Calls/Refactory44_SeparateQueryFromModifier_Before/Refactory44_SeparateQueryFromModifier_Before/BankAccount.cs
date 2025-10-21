using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory44_SeparateQueryFromModifier_Before
{
    class BankAccount
    {
        private double _balance;

        public BankAccount(double initialBalance)
        {
            _balance = initialBalance;
        }

        // Phương thức vừa trả về số dư, vừa in ra màn hình (modifier + query)
        public double GetBalance()
        {
            Console.WriteLine($"Current balance is {_balance}");
            _balance -= 10; // Trừ phí kiểm tra số dư
            return _balance;
        }
    }
}
