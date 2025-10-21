using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory40_Introduce_Assertion_Before
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee { Name = "Alice", Salary = 5000 };
            emp.IncreaseSalary(10);
            Console.WriteLine($"New salary of {emp.Name}: {emp.Salary}");

            // Giả sử ta nhập sai phần trăm (âm), lương vẫn giữ nguyên hoặc giảm mà không cảnh báo.
            emp.IncreaseSalary(-50);
            Console.WriteLine($"After invalid update: {emp.Salary}");

            Console.ReadLine();
        }
    }
}
