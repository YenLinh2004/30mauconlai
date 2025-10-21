namespace Refactory_65PullUpField_After
{
    // ✅ Lớp cha chứa các field trùng nhau
    class Employee
    {
        protected string Name;
        protected double BaseSalary;

        public Employee(string name, double baseSalary)
        {
            Name = name;
            BaseSalary = baseSalary;
        }
    }
}
