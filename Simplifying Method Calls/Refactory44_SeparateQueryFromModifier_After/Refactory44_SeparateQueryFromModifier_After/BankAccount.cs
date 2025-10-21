using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory44_SeparateQueryFromModifier_After
{
    class BankAccount
    {
        private double _balance;

        public BankAccount(double initialBalance)
        {
            _balance = initialBalance;
        }

        // Query – chỉ trả về thông tin
        public double GetBalance()
        {
            return _balance;
        }

        // Modifier – chỉ thay đổi trạng thái
        public void DeductInquiryFee()
        {
            _balance -= 10;
        }
    }
}
