using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    // Trước khi refactor:
    // Lớp Employee chứa cả logic của Salesman và Engineer
    class Employee
    {
        private string _name;
        private bool _isSalesman;

        public Employee(string name, bool isSalesman)
        {
            _name = name;
            _isSalesman = isSalesman;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Tên nhân viên: {_name}");
            if (_isSalesman)
            {
                Console.WriteLine(" -> Là nhân viên kinh doanh, có chỉ tiêu doanh số 100 sản phẩm/tháng.");
            }
            else
            {
                Console.WriteLine(" -> Là kỹ sư, không có chỉ tiêu doanh số.");
            }
        }
    }
}
