using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6
{
    public abstract class Creature
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }

        public abstract decimal CalcSalary();

    }
}
