using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory40_Introduce_Assertion_After
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee { Name = "Alice", Salary = 5000 };
            emp.IncreaseSalary(10);
            Console.WriteLine($"New salary of {emp.Name}: {emp.Salary}");

            // Câu này sẽ kích hoạt Debug.Assert nếu chạy trong chế độ Debug
            emp.IncreaseSalary(-20);

            Console.ReadLine();
        }
    }
}
