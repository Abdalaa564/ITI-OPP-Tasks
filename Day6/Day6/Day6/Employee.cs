using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6
{
    public class Employee : Creature
    {
        public override decimal CalcSalary()
        {
            return Salary;
        }
    }
}
