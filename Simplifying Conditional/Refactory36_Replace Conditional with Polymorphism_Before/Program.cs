using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory36_Replace_Conditional_with_Polymorphism_Before
{
    internal class Program
    {
        static void Main()
        {
            Bird european = new Bird(BirdType.European);
            Bird african = new Bird(BirdType.African, numberOfCoconuts: 2);
            Bird norwegian = new Bird(BirdType.NorwegianBlue, voltage: 3, isNailed: false);

            Console.WriteLine($"European speed: {european.GetSpeed()}");
            Console.WriteLine($"African speed: {african.GetSpeed()}");
            Console.WriteLine($"Norwegian Blue speed: {norwegian.GetSpeed()}");
        }
    }
}
