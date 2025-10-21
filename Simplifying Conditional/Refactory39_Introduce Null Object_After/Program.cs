using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory39_Introduce_Null_Object_After
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Order order = new Order(); // Customer = null

            // ✅ Dùng Null Object thay vì null
            Customer customer = order.Customer ?? new NullCustomer();

            Plan plan = customer.GetPlan();

            Console.WriteLine($"Current plan: {plan.Name}");
            Console.ReadLine();
        }
    }
}
