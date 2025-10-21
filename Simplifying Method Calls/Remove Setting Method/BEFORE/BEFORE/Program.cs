using System;

class Customer
{
    private string name;

    public Customer(string name)
    {
        this.name = name;
    }

    public string GetName()
    {
        return name;
    }

    public void SetName(string newName)
    {
        name = newName;
    }
}

class Program
{
    static void Main()
    {
        Customer customer = new Customer("Alice");
        Console.WriteLine(customer.GetName());  // Alice

        // Có thể thay đổi tên — không an toàn
        customer.SetName("Bob");
        Console.WriteLine(customer.GetName());  // Bob
    }
}

