using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory39_Introduce_Null_Object_Before
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Order order = new Order(); // Customer = null
            Customer customer = order.Customer;

            Plan plan;

            if (customer == null)
            {
                plan = Plan.Basic();
            }
            else
            {
                plan = customer.GetPlan();
            }

            Console.WriteLine($"Current plan: {plan.Name}");
            Console.ReadLine();
        }
    }
}
