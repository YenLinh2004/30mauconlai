using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory34_Consolidate_Duplicate
{
    internal class Program
    {
        static void Main()
        {
            Order order1 = new Order(1000, true);
            Order order2 = new Order(1000, false);

            order1.ProcessOrder();
            order2.ProcessOrder();
        }
    }
}
