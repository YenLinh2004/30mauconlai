using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExtractSubclass_After
{
    // Lớp con Salesman kế thừa Employee, chứa hành vi riêng
    class Salesman : Employee
    {
        public Salesman(string name) : base(name)
        {
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"Tên nhân viên: {Name}");
            Console.WriteLine(" -> Là nhân viên kinh doanh, có chỉ tiêu doanh số 100 sản phẩm/tháng.");
        }
    }
}
