using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory41_Add_Parameter_Before
{
    public class Customer
    {
        public string Name { get; set; }

        public string GetContact()
        {
            // Luôn trả về thông tin mặc định, không dựa vào thời gian
            return $"Customer {Name} - Regular Contact Info";
        }
    }
}
