using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4
{
    public class Employee
    {
        public int Ssn { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public Department DeptName { get; set; }
        public HireDate HireDate { get; set; }
        public Employee() { }
        public Employee(int ssn, string name, int age, Department deptName, HireDate hireDate)
        {
            this.Ssn = ssn; this.Name = name; this.Age = age;
            this.DeptName = deptName; this.HireDate = hireDate;
        }

        public void readInfo(ref int Ssn, ref string Name, ref int Age)
        {
            Ssn = int.Parse(Console.ReadLine());
            Name = Console.ReadLine();
            Age = int.Parse(Console.ReadLine());
        }
        public void ShowInfo(int Ssn, string Name, int Age)
        {
            Console.WriteLine($"ID: {Ssn}, Name: {Name}, Age: {Age}");
        }

    }
}
