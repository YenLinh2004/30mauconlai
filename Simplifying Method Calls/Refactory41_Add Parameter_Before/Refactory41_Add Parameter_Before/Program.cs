using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory41_Add_Parameter_Before
{
    class Program
    {
        static void Main(string[] args)
        {
            Customer c = new Customer { Name = "Linh" };
            Console.WriteLine(c.GetContact());
        }
    }
}
