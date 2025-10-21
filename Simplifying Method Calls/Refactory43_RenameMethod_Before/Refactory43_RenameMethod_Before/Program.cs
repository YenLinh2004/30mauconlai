using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory43_RenameMethod_Before
{
    class Program
    {
        static void Main(string[] args)
        {
            Employee e = new Employee { Name = "Linh", Salary = 1000 };
            Console.WriteLine($"Annual data: {e.GetData()}");
        }
    }
}
