namespace Day5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Circle c = new Circle();
            c.x = 7;
            c.y = 5;
            c.radius = 7.7;
            c.Display();
            Console.WriteLine(c.ToString());

            Persian p1 = new Persian("aaa", 2, "White");
            Persian p2 = new Persian("ssss", 2, "White");
            Persian p3 = new Persian("dddd", 2, "Gray");
            Console.WriteLine(p1.Equals(p2));
            Console.WriteLine(p1.Equals(p3));
        }
    }
}
