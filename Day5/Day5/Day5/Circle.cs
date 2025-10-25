using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Day5
{
    class Circle : Shape
    {
        public double radius { get; set; }
        public Circle() {
            _internalname = "Accessible _internalname";
            _protectedname = "Accessible _protectedname";
            _protectedinternalname = "Accessible _protectedinternalname";

        }
        public double Area() {
            return Math.PI * radius * radius;
        }
        public virtual double Area(double radius) {
            return Math.PI * radius * radius;
        }
        public override void Display()
        {
            Console.WriteLine($"radius {radius}, Shape: ({x}, {y}) Area {Area(7)}");
        }
        public override string ToString() {
            return $"{radius} {Area(7)}";
        }
    }
}
