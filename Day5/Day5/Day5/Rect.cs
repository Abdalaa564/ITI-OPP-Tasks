using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day5
{
    class Rect : Shape
    {
        public Rect(int x, int y) : base(x, y) {
            Console.WriteLine("");
        }
        public void Access()
        {
            Console.WriteLine(_internalname);
            Console.WriteLine(_protectedname);
            Console.WriteLine(_protectedinternalname); 
        }
    }

    class Ellipse : Circle {
        public double radius2 { get; set; }
        public new void Display()
        {
            Console.WriteLine($"Ellipse radius {radius2}");
        }
        public override double Area(double radius)
        {
            return Math.PI * radius * radius2;
        }
    }
}
