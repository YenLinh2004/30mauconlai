using System;

class Customer
{
    public double AmountInvoicedIn(DateTime start, DateTime end)
    {
        Console.WriteLine($"Calculating invoiced amount from {start.ToShortDateString()} to {end.ToShortDateString()}");
        return 1000.0;
    }

    public double AmountReceivedIn(DateTime start, DateTime end)
    {
        Console.WriteLine($"Calculating received amount from {start.ToShortDateString()} to {end.ToShortDateString()}");
        return 800.0;
    }

    public double AmountOverdueIn(DateTime start, DateTime end)
    {
        Console.WriteLine($"Calculating overdue amount from {start.ToShortDateString()} to {end.ToShortDateString()}");
        return 200.0;
    }
}

class Program
{
    static void Main()
    {
        Customer customer = new Customer();
        DateTime start = new DateTime(2025, 1, 1);
        DateTime end = new DateTime(2025, 3, 31);

        customer.AmountInvoicedIn(start, end);
        customer.AmountReceivedIn(start, end);
        customer.AmountOverdueIn(start, end);
    }
}
