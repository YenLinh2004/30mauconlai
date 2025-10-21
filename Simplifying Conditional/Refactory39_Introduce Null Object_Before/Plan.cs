using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory39_Introduce_Null_Object_Before
{
    public class Plan
    {
        public string Name { get; set; }
        public static Plan Basic() => new Plan { Name = "Basic Plan" };
    }
}
