using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory42_RemoveParameter_Before
{
    class Program
    {
        static void Main(string[] args)
        {
            Order order = new Order(100, 0.1);
            Console.WriteLine("Total: " + order.CalculateTotal(0.1));
        }
    }
}
