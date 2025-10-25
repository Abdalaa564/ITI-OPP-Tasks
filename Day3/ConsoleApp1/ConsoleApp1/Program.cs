using System.Numerics;

namespace ConsoleApp1
{
    internal class Program
    {
        class complex
        {
            public double re;
            public double im;
            public complex() { }
            public complex(double _re)
            {
                re = _re; im = 0;
            }

            public complex(double _re, double _im)
            {
                re = _re; im = _im;
            }
            public void Print()
            {
                string sign = im >= 0 ? "+" : "-";
                Console.WriteLine($"{re} {sign} {Math.Abs(im)}i");
            }

            static void Main(string[] args)
            {
                Console.WriteLine("Hello, World!");
                complex c1 = new complex();
                c1.Print();
                complex c2 = new complex(3);
                c2.Print();
                complex c3 = new complex(3, -4);
                c3.Print();
            }
        }
    }
}
