using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6
{
    public class AreaManager : Manager
    {
        public decimal bigBonus { get; set; }
        public sealed override decimal CalcSalary()
        {
            return base.CalcSalary() + bigBonus;
        }
    }
}
