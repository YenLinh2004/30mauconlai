using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory38_Replace_Nested_Conditional_with_Guard_Clauses_Before
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee { IsRetired = true };
            Console.WriteLine("Total Pay: " + emp.GetPayAmount());
            Console.ReadLine();
        }
    }
}
