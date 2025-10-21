using System;

class Employee
{
    private int type;

    public Employee(int type)
    {
        this.type = type;
        Console.WriteLine("Initializing employee...");
        // Giả sử đây là logic phức tạp
        // (gọi database, validate dữ liệu, v.v.)
    }
}

class Program
{
    static void Main()
    {
        Employee e = new Employee(1);
    }
}
