using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory37_Remove_Control_Flag_After
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<string> people = new List<string> { "Anna", "John", "David", "Mary" };

            foreach (var person in people)
            {
                if (person == "John")
                {
                    Console.WriteLine($"{person} found! Sending email...");
                    break; // ← Dừng luôn, không cần control flag
                }
            }

            Console.ReadLine();
        }
    }
}
