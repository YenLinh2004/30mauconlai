using System;

namespace ParameterizeMethod_Before
{
    class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee(1000);
            emp.FivePercentRaise();
            emp.TenPercentRaise();
        }
    }

    class Employee
    {
        private double salary;

        public Employee(double initialSalary)
        {
            salary = initialSalary;
        }

        // Hàm tăng 5%
        public void FivePercentRaise()
        {
            salary += salary * 0.05;
            Console.WriteLine($"After 5% raise: {salary}");
        }

        // Hàm tăng 10%
        public void TenPercentRaise()
        {
            salary += salary * 0.10;
            Console.WriteLine($"After 10% raise: {salary}");
        }
    }
}

