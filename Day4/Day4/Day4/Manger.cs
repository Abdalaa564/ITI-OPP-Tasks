using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4
{
    public class Manger : Employee
    {
        public string Title { get; set; }
        public Manger(int ssn, string name, int age, Department dept, HireDate hireDate, string title)
            : base(ssn, name, age, dept, hireDate)
        {
            Title = title;
        }
    }
}
