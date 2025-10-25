namespace OOP_Day_1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Read /Write
            ////Console.Write("Hello");
            ////Console.WriteLine("World");
            //Console.WriteLine("Plz enter your name");
            //string Name,Name2;
            //Name=Name2=Console.ReadLine();

            ////Console.WriteLine("Your Name is "+Name);
            //Console.WriteLine("Your Name is {0} and Your Other Name is {1}", Name,Name2);
            //Console.WriteLine($"Your Name is {Name}"); 
            #endregion

            //int Input1=0, Input2=0;
            //Console.WriteLine("Plz enter first Number");
            ////Input1 = int.Parse("1");
            //Input1 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Plz enter Second Number");
            //Input2= int.Parse(Console.ReadLine());
            ////int sum = Input1 + Input2;
            ////Console.WriteLine("Sum is = {0}", sum);
            //Console.WriteLine("Sum is = {0}",Input1+Input2);
            //Console.Read();

            #region Casting
            //int x = 8;
            //float y = 3.5f;

            //x=(int)y;//explicity casting
            //y=x;//implicity casting 
            #endregion

            #region Operator
            int x = 34, y = 45, z = 1;
            int result = ((x * y) + z / x);
            //((34*45)+1/34)

            //bool Result = (x + y) > (x + z);
            bool Result = ((x + y) > (x + z)) || ((x + z) > (x + x));

            bool Res = ((x + y) > (x + z)) ? true : false;
            string Result2 = ((x + y) > (x + z)) ? "True" : "false";

            #endregion

            #region If 

            //Console.WriteLine("Enter Your Age");
            //int Age = int.Parse(Console.ReadLine());
            //// if (Age > 18 && Age < 60)//
            //     Console.WriteLine("You can join");

            //if (Age > 18 && Age < 60)//
            //    Console.WriteLine("You can join");
            //else
            //{
            //    Console.WriteLine("You can't join");
            //}

            //if (Age > 18 && Age <= 25)//
            //    Console.WriteLine("You can join .net Track");
            //else if (Age > 25 && Age < 45)
            //{
            //    Console.WriteLine("You Can join PHP Track");
            //}
            //else
            //{
            //    Console.WriteLine("You can't Join");
            //}


            #endregion

            #region switch
            //Console.WriteLine("Plz enter Your Color");
            //string Color= Console.ReadLine();
            //switch (Color)
            //{
            //    case"Red":
            //        {
            //            Console.WriteLine("Red Color");
            //            //return 
            //            break;
            //        }
            //    case "Blue":
            //    case "Yellow":
            //        {
            //            Console.WriteLine("Blue/Yellow Color");
            //            break;
            //        }

            //    default:
            //        {
            //            Console.WriteLine("No Color");
            //            break;
            //        }
            //} 
            #endregion

            #region Loop
            //int i = 0;
            //for (; i < 10; )
            //{
            //    //i++;
            //    Console.WriteLine(i);
            //    i++;
            //}
            //for (;;)
            //{
            //    Console.Write("A");
            //}
            //int i = 0;
            //for (; i < 10;)
            //{
            //    //i++;
            //    Console.WriteLine(i);
            //    //i++;
            //}

            //float ScoreResu=0;
            ////do 
            ////{
            ////    Console.WriteLine("Plz enter your Score");
            ////    ScoreResu= float.Parse(Console.ReadLine());
            ////}
            ////while (!(ScoreResu>50&& ScoreResu<100));

            ////Console.WriteLine("Plz enter your Score");
            ////ScoreResu = float.Parse(Console.ReadLine());

            ////while (ScoreResu > 50 && ScoreResu < 100)
            ////{
            ////    Console.WriteLine("SSS");
            ////} 
            #endregion

            #region break/continue
            //for (int i = 0; i < 10; i++)
            //{
            //    if (i == 5)
            //    {
            //        //break;//break Loop
            //        //Console.WriteLine("Ahmed");
            //        continue;//Ignor Current Step
            //    }
            //    Console.WriteLine(i);
            //} 
            #endregion

            #region Nested IF
            //Console.WriteLine("Plz enter Gender");
            //string Gender=Console.ReadLine();

            //if (Gender == "Female")
            //{
            //    Console.WriteLine("Enter Your Age");
            //    int Age  = int.Parse(Console.ReadLine());
            //    if (Age>20&& Age<60)
            //    {
            //        ///
            //    }
            //} else if (Gender == "Male")
            //{
            //    Console.WriteLine("Plz enter Your Weight");
            //    float Weight= float.Parse(Console.ReadLine());
            //    if (Weight > 60 && Weight < 90)
            //    {
            //        //
            //    }
            //}

            #endregion

            #region Nested Loop
            //for (int i = 0; i < 10; i++)
            //{
            //    for (int X = 0; X < 5; X++)
            //    {
            //        Console.WriteLine(x * i);
            //    }
            //} 
            #endregion

            #region One- Dim Array 
            //int[] Numbers;

            //int[] Numbers = new int[10];
            //int[] Numbers = new int[10] { 1,2,3,4,5,5,6,7,8,9};
            //int[] Numbers = { 1,2,3,4,5,5,6,7,8,9};
            //int[] Numbers = [1,2,3,4,5,5,6,7,8,9];

            //Numbers[0] = 400;
            //Numbers[1] = 500;
            //Numbers[2] = 600;
            //Console.WriteLine(Numbers[3]);
            //Numbers[11] = 600;
            //for (int i = 0; i < 10; i++)
            //{
            //    Console.WriteLine("Enter Number  of index {0}",i+1);
            //    Numbers[i] = int.Parse(Console.ReadLine());
            //}

            //Console.WriteLine("Plz enter Number Of Student");
            //int Size = int.Parse(Console.ReadLine());  
            //string [] Names= new string[Size];
            ////Size = 2;
            ////for (int i = 0; i < Size; i++)
            ////for (int i = 0; i < Names.Length; i++)
            ////for (int i = 0; i < Names.GetLength(0); i++)
            ////{
            ////    Console.WriteLine("Enter Name of Student {0}",i+1);
            ////    Names[i] = Console.ReadLine();
            ////}
            ////Console.WriteLine("Your Student :");
            ////for (int i = 0; i < Size; i++)
            ////{
            ////    Console.WriteLine("Name of Student {0}  is {1} ", i + 1, Names[i]);
            ////}

            #endregion

            #region Two Dim Array 
            //int[,] Arr = new int[3, 2];//[Row,Column]
            //int[,] Arr1 = new int[3, 2] { { 1, 2 }, { 2, 45 }, { 3, 45 } };
            ////Arr[1, 2] = 200;
            ////int Y = Arr[1, 1];

            ////Console.WriteLine(Arr.Length);
            ////Console.WriteLine(Arr.GetLength(0));
            ////Console.WriteLine(Arr.GetLength(1));

            //for (int i = 0; i < Arr.GetLength(0); i++)//For Rows
            //{
            //    for (int j = 0; j < Arr.GetLength(1); j++)//For Columns
            //    {
            //        Console.WriteLine("Enter Value of ({0},{1})", (i + 1), (j + 1));
            //        Arr[i, j] = int.Parse(Console.ReadLine());
            //    }

            //}
            //Console.WriteLine("##################");

            //for (int i = 0; i < Arr.GetLength(0); i++)//For Rows
            //{
            //    for (int j = 0; j < Arr.GetLength(1); j++)//For Columns
            //    {
            //        Console.WriteLine(" Value of ({0},{1})", (i + 1), (j + 1), Arr[i, j]);
            //    }
            //} 
            #endregion

            #region JaggedArray

            int[] OneDim = new int[2];

            int[,] TwoDim = new int[2, 4];

            int[][] JaggedArray = new int[3][];

            //JaggedArray[0] = new int[2];
            //JaggedArray[1]= new int[20];
            //JaggedArray[2]= new int[23];

            //JaggedArray[0][1] = 123;
            ////for (int i = 0; i < JaggedArray[0].Length; i++)
            ////{
            ////    //JaggedArray[0][i]=
            ////}
            //for (int i = 0; i < JaggedArray.Length; i++)
            //{
            //    for (int j = 0; j < JaggedArray[i].Length; j++)
            //    {
            //        //JaggedArray[i][j] =

            //    }
            //} 
            #endregion


            Console.Read();

        }
    }
}
