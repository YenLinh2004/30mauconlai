using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory41_AddParameter_After
{
    public class Customer
    {
        public string Name { get; set; }

        public string GetContact(DateTime currentTime)
        {
            if (currentTime.Hour >= 9 && currentTime.Hour <= 17)
                return $"Customer {Name} - Office Contact Info";
            else
                return $"Customer {Name} - After Hours Contact Info";
        }
    }
}
