using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day5
{
    class Shape
    {
        public int x { get; set; }
        public int y { get; set; }
        internal string _internalname;
        protected string _protectedname;
        protected internal string _protectedinternalname;

        public Shape() { }
        public Shape(int _x, int _y)
        {
            x = _x; y = _y;
        }
        public virtual void Display() {
            Console.WriteLine($"Shape: ({x}, {y})");
        }
    }
}
