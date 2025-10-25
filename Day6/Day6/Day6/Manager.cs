using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6
{
    public class Manager : Employee
    {
        public decimal SalaryOvertime { get; set; }
        public override decimal CalcSalary()
        {
            return base.CalcSalary() + SalaryOvertime;
        }
    }
}
