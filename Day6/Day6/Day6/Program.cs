using System.Numerics;

namespace Day6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            ComplexNumber c1 = new ComplexNumber(5, 7);
            Console.WriteLine(c1.GetMagnitude());

            ComplexNumber c2 = new ComplexNumber(1, 2);
            ComplexNumber b = c1 + c2;
            Console.WriteLine("c1 + c2 = " + b);

            ComplexNumber v = c1 - c2;
            Console.WriteLine("c1 - c2 = " + v);

            ComplexNumber k = ++c2;
            Console.WriteLine("++c1 = " + k);

            ComplexNumber l = --c2;
            Console.WriteLine("--c2 = " + l);

            Console.WriteLine("c1 <= c2 ? " + (c1 <= c2));
            Console.WriteLine("c1 >= c2 ? " + (c1 >= c2));


            //implicit
            ComplexNumber c3 = new ComplexNumber(1.2, 1.2);
            double a = c3;
            Console.WriteLine(a);
            double abd = 3.2;
            ComplexNumber abd1 = (ComplexNumber)abd;
            Console.WriteLine(abd1);
            int x = 5;
            ComplexNumber abd2 = (ComplexNumber)x;
            Console.WriteLine(abd2);


            //Equals
            var z1 = new ComplexNumber(1, 2);
            var z2 = new ComplexNumber(1, 2);
            Console.WriteLine(z1.Equals(z2));


            // Abstract Type , Seald Class
            AreaManager q = new AreaManager
            {
                ID = 1,
                Name = "Ali",
                Salary = 10000,
                bigBonus = 2000
            };
            Console.WriteLine($"Manager Salary: {q.CalcSalary()}");

            CEO ceo = new CEO
            {
                ID = 2,
                Name = "Hassan",
                Salary = 20000,
                SalaryOvertime = 5000,
                bigBonus = 3000,
                bigBigBonus = 10000
            };
            Console.WriteLine($"CEO Salary: {ceo.CalcSalary()}");
        }
    }
}
