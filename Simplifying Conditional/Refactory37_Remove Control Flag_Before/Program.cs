using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory37_Remove_Control_Flag_Before
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<string> people = new List<string> { "Anna", "John", "David", "Mary" };
            bool found = false;

            foreach (var person in people)
            {
                if (!found)
                {
                    if (person == "John")
                    {
                        Console.WriteLine($"{person} found! Sending email...");
                        found = true; // ← Control flag
                    }
                }
            }

            if (!found)
            {
                Console.WriteLine("John not found!");
            }

            Console.ReadLine();
        }
    }
}
