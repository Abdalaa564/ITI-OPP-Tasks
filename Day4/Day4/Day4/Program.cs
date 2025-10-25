using System.Runtime.Intrinsics.X86;
using System.Xml.Linq;

namespace Day4
{
    internal class Program
    {





        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Department d1 = new Department(1, "admin");
            HireDate h1 = new HireDate(1, 13, 2000);
            Employee e1 = new Employee(3000113, "Abdalaa", 25, d1, h1);
            Console.WriteLine($"SSN: {e1.Ssn}, Name: {e1.Name}, Age: {e1.Age}");
            Console.WriteLine($"Department: {e1.DeptName.DeptName}");
            Console.WriteLine($"Hire Date: {e1.HireDate.Day}/{e1.HireDate.Month}/{e1.HireDate.Year}");
            //****************
            Employee[] myEmp = new Employee[3];
            for (int i = 0; i < myEmp.Length; i++)
            {
                int id = 0;
                string name = "";
                int age = 0;
                myEmp[i] = new Employee();
                myEmp[i].readInfo(ref id, ref name, ref age);
                myEmp[i].ShowInfo(id, name, age);
            }

        }
    }
}
