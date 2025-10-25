namespace Day1_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //*************question *************

            //int[] arr1 = new int[5] { 1, 2, 3, 4, 5 };
            //for (int i = 0; i < arr1.Length; i++)
            //{
            //    Console.WriteLine(arr1[i]);
            //}
            //Console.WriteLine("###############");
            //*************question 1*************

            //int[] arr2 = { 5, 4, 2, -1, -33, 55, 66, 77, 88, 100 };

            //int min = arr2[0];
            //int max = arr2[0];
            //for (int i = 0; i < arr2.Length; i++)
            //{
            //    if (min > arr2[i])
            //    {
            //        min = arr2[i];

            //    }
            //    if (max < arr2[i])
            //    {
            //        max = arr2[i];
            //    }
            //}

            //Console.WriteLine($"min{min}: max{max}");

            //Console.WriteLine("###############");
            //*************question 2*************

            //int[] arr3 = { 5, 4, 2, -1, -33, 55, 66, 77, 88, 100 };

            //int temp = 0;
            //for (int i = 0; i < arr3.Length; i++)
            //{
            //    for (int j = i+1; j < arr3.Length; j++)
            //        if (arr3[i] > arr3[j])
            //        {
            //            temp = arr3[i];
            //            arr3[i] = arr3[j];
            //            arr3[j] = temp;
            //        }
            //}
            //for (int i = 0; i < arr3.Length; i++)
            //{
            //    Console.WriteLine(arr3[i] + " ");
            //}
            //Console.WriteLine("###############");

            //*************question 3*************

            //int[] arr4 = { 4, 5, 6, 7, 8, 9, 2, 3, 66, 77, 88, 99, 100 };
            //Console.Write("Enter number to search index: ");
            //int index = int.Parse(Console.ReadLine());

            //bool x_index = false;
            //for (int i = 0; i < arr4.Length; i++)
            //{
            //    if (arr4[i] == index)
            //    {
            //        Console.WriteLine($"Found at index {i}");
            //        x_index = true;
            //    }
            //}


            //Console.WriteLine("###############");

            //*************question 4*************

            double[,] x1 = new double[3, 2];
            double[,] y1 = new double[2, 1];
            double[,] z1 = new double[3, 1];

            //Console.WriteLine("Enter elements for 3x2 matrix A:");
            //for (int i = 0; i < 3; i++)
            //    for (int j = 0; j < 2; j++)
            //        x1[i, j] = double.Parse(Console.ReadLine());

            //Console.WriteLine("Enter elements for 2x1 matrix B:");
            //for (int i = 0; i < 2; i++)
            //    y1[i, 0] = double.Parse(Console.ReadLine());

            //// Matrix multiplication
            //for (int i = 0; i < 3; i++)
            //{
            //    z1[i, 0] = 0;
            //    for (int k = 0; k < 2; k++)
            //    {
            //        z1[i, 0] += x1[i, k] * y1[k, 0];
            //    }
            //}

            //Console.WriteLine("Resultant 3x1 matrix C:");
            //for (int i = 0; i < 3; i++)
            //    Console.WriteLine(z1[i, 0]);

            //Console.WriteLine("###############");

            //*************question 5*************

            //int[,] arr = new int[3, 4];

            //for (int i = 0; i < arr.GetLength(0); i++)
            //{
            //    for (int j = 0; j < arr.GetLength(1); j++)
            //    {
            //        Console.WriteLine("enter value");
            //        arr[i, j] = int.Parse(Console.ReadLine());
            //    }
            //}
            //for (int i = 0; i < arr.GetLength(0); i++)
            //{
            //    for (int j = 0; j < arr.GetLength(1); j++)
            //    {
            //        Console.WriteLine($"{arr[i,j]},");
            //    }
            //}

            //Console.WriteLine("###############");


            //*************question 6*************
            DateTime today = DateTime.Today;
            int year, month, day;

            do
            {
                Console.Write("plz enter your year from 1980 : 2023: ");
            } while (!int.TryParse(Console.ReadLine(), out year) || year < 1980 || year > today.Year);

            do
            {
                Console.Write("plz enter your month (1–12): ");
            } while (!int.TryParse(Console.ReadLine(), out month) || month < 1 || month > 12);

            int maxDay = DateTime.DaysInMonth(year, month);

            do
            {
                Console.Write($"plz enter your day (1–{maxDay}): ");
            } while (!int.TryParse(Console.ReadLine(), out day) || day < 1 || day > maxDay);

            DateTime birthDate = new DateTime(year, month, day);

            if (birthDate > today)
            {
                Console.WriteLine("Birthdate must not be in the future.");
                return;
            }

            int years = today.Year - birthDate.Year;
            int months = today.Month - birthDate.Month;
            int days = today.Day - birthDate.Day;

            if (days < 0)
            {
                DateTime prevMonth = today.AddMonths(-1);
                days += DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);
                months--;
            }

            if (months < 0)
            {
                months += 12;
                years--;
            }
            Console.WriteLine($"you’re {years} y  {months} months and {days} days");

            //Console.WriteLine("###############");
            //*************question 7*************

            string choice;
            do
            {
                Console.Write("plz enter first number: ");
                double num1 = double.Parse(Console.ReadLine());

                Console.Write("plz enter second number: ");
                double num2 = double.Parse(Console.ReadLine());

                Console.Write("plz enter operator (+, -, *, /)");
                string op = Console.ReadLine();

                double result = 0;
                bool v1 = true;

                switch (op)
                {
                    case "+":
                        result = num1 + num2;
                        break;
                    case "-":
                        result = num1 - num2;
                        break;
                    case "*":
                        result = num1 * num2;
                        break;
                    case "/":
                        if (num2 != 0)
                            result = num1 / num2;
                        else
                        {
                            Console.WriteLine("Cannot divide by zero.");
                            v1 = false;
                        }
                        break;
                    default:
                        Console.WriteLine("Invalid operator.");
                        v1 = false;
                        break;
                }

                if (v1)
                    Console.WriteLine($"Result: {result}");

                Console.Write("Continue? (y/n): ");
                choice = Console.ReadLine();
            } while (choice.ToLower() == "y");
        }
    }
}
