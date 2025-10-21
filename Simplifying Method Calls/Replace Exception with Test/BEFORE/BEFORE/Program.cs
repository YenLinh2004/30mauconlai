using System;

class DataAnalyzer
{
    private double[] values = { 10.5, 20.0, 30.25 };

    public double GetValueForPeriod(int periodNumber)
    {
        try
        {
            return values[periodNumber];
        }
        catch (IndexOutOfRangeException e)
        {
            Console.WriteLine("Error: Period number out of range!");
            return 0;
        }
    }
}

class Program
{
    static void Main()
    {
        DataAnalyzer analyzer = new DataAnalyzer();
        Console.WriteLine(analyzer.GetValueForPeriod(5)); // Gây exception
    }
}
