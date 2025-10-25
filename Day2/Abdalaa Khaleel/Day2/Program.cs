using System.Numerics;
using System.Xml.Linq;

namespace Day2
{
    internal class Program
    {

        // *********0-Try Array with VT and RT************
        //static void Main(string[] args)
        //{
        //    int[] myNum = { 10, 20, 30, 40 };
        //    Console.WriteLine(myNum[0]);

        //    string[] cars = { "Volvo", "BMW", "Ford", "Mazda" };
        //    Console.WriteLine(cars[0]);
        //}

        //**************1-one employee read and write***************
        //class emp1
        //{
        //    public int Id { get; set; }
        //    public string Name { get; set; }
        //    public int Age { get; set; }
        //    //public emp1(int _id, string _name, int _age)
        //    //{
        //    //    Id = _id;
        //    //    Name = _name;
        //    //    Age = _age;
        //    //}

        //    public void readInfo(ref int id, ref string name, ref int age)
        //    {
        //        id = int.Parse(Console.ReadLine());
        //        name = Console.ReadLine();
        //        age = int.Parse(Console.ReadLine());
        //    }
        //    public void ShowInfo(int id, string name, int age) {
        //        Console.WriteLine($"ID: {id}, Name: {name}, Age: {age}");
        //    }


        //}
        //static void Main(string[] args)
        //{
        //    Console.WriteLine("Hello, World!");

        //    int id = 1;
        //    string name = "Abdalaa";
        //    int age = 25;
        //    emp1 myEmp = new emp1();
        //    Console.WriteLine(myEmp.ToString());

        //    myEmp.readInfo(ref id, ref name, ref age);
        //    //Console.WriteLine($"ID: {id}, Name: {name}, Age: {age}");
        //    myEmp.ShowInfo(id, name, age);

        //}


        //*********** 2-array of 3 employees read and write************

        //class emp2
        //{
        //    public int Id { get; set; }
        //    public string Name { get; set; }
        //    public int Age { get; set; }

        //    public void readInfo(ref int id, ref string name, ref int age)
        //    {
        //        id = int.Parse(Console.ReadLine());
        //        name = Console.ReadLine();
        //        age = int.Parse(Console.ReadLine());
        //    }
        //    public void ShowInfo(int id, string name, int age)
        //    {
        //        Console.WriteLine($"ID: {id}, Name: {name}, Age: {age}");
        //    }
        //}
        //static void Main(string[] args)
        //{
        //    //emp2[] myEmp = { new emp2 {Id = 1, Name = "abdalaa", Age = 25 }
        //    //               , new emp2 {Id = 2, Name = "abd", Age = 26 }
        //    //               , new emp2 {Id = 3, Name = "a", Age = 24 }
        //    //};
        //    emp2[] myEmp = new emp2[3];
        //    for (int i = 0; i < myEmp.Length; i++)
        //    {
        //        int id = 0;
        //        string name = "";
        //        int age = 0;
        //        myEmp[i] = new emp2();
        //        myEmp[i].readInfo(ref id, ref name, ref age);
        //        myEmp[i].ShowInfo(id, name, age);
        //    }

        //}

        //*********3-array of 10 employees and choose index*********

        //class emp3
        //{
        //    public int Id { get; set; }
        //    public string Name { get; set; }
        //    public int Age { get; set; }

        //    public void readInfo()
        //    {
        //        Id = int.Parse(Console.ReadLine());
        //        Name = Console.ReadLine();
        //        Age = int.Parse(Console.ReadLine());
        //    }
        //    public void ShowInfo()
        //    {
        //        Console.WriteLine($"ID: {Id}, Name: {Name}, Age: {Age}");
        //    }
        //}
        //static void Main(string[] args) {
        //    emp3[] myEmp = new emp3[10];
        //    for (int i = 0; i < myEmp.Length; i++)
        //    {
        //        myEmp[i] = new emp3();
        //        myEmp[i].readInfo();
        //        myEmp[i].ShowInfo();
        //    }
        //    Console.Write("Enter index to show  emps (0 to 9): ");
        //    int index = int.Parse(Console.ReadLine());
        //    Console.WriteLine($"Employee at index {index}:");
        //    myEmp[index].ShowInfo();
        //}



        //[class Complex]
        //*********4-real ,img ,setr seti ,getr,geti,print,Add*********

        class Complexxx
        {
            
        }
        static void Main(string[] args)
        {
            Complex z1 = new Complex(3, 4);
            Complex sum = z1 ;
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Sum: {sum.Real} + {sum.Imaginary}i");
            Complex z2 = new Complex(3, -4);
            Complex sum1 = z2;
            string sign = sum1.Imaginary >= 0 ? "+" : "-";
            Console.WriteLine($"Sum: {sum.Real} {sign} {Math.Abs(sum.Imaginary)}i");
        }
    }
}
