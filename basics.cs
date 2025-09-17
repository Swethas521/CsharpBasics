// using System;

// namespace AbstractioninCsharp
// {
//     abstract class Remotecontrol
//     {
//         static void Main(string[] args)
//         {
//             TV remote = new TV();
//             remote.TurnOn();
//             remote.TurnOff();
//         }
//     }
//     public class TV
//     {
//         public void TurnOn()
//         {
//             Console.WriteLine("TV is now ON.");
//         }
//         public void TurnOff()
//         {
//             Console.WriteLine("TV is now OFF.");
//         }
//         private void Actual_Implemention_turnOn()
//         {
//             Console.WriteLine("turn on the TV Implementation");
//         }

//     private void Actual_Implemention_turnOff()
//     {
//         Console.WriteLine("turn off the TV Implementation");
//     }
//      }
// }

//     //   interface IRemoteControl
//     // //     {
//     // //         void TurnOn();
//     // //         void TurnOff();
//     // //     }
//     // //     class TV : IRemoteControl
//     // //     {
//     // //         public void TurnOn()
//     // //         {
//     // //             Console.WriteLine("TV is now ON.");
//     // //         }
//     // //         public void TurnOff()
//     // //         {
//     // //             Console.WriteLine("TV is now OFF.");
//     // //         }
// }
// abstract class Shape
// {
//     public abstract void Draw();
//     public void Move()
//     {
//         Console.WriteLine("Shape moved.");
//     }
// }


// public interface IRemoteControl
// {
//     void TurnOn();
//     void TurnOff();
// }
// public class TV : IRemoteControl
// {
//     public void TurnOn()
//     {
//         Console.WriteLine("TV is now ON.");
//     }

//     public void TurnOff()
//     {
//         Console.WriteLine("TV is now OFF.");
//     }
// }
// // public abstract class ATM
// // {
// //     public abstract void Withdraw(decimal amount);
// //     public abstract void Deposit(decimal amount);
// //     public abstract void CheckBalance();
// // }
 
// // public class BankATM : ATM
// // {
// //     private decimal balance = 1000;
 
// //     public override void Withdraw(decimal amount)
// //     {
// //         if (balance >= amount)
// //         {
// //             balance -= amount;
// //             Console.WriteLine($"Withdrew {amount}. New balance: {balance}");
// //         }
// //         else
// //         {
// //             Console.WriteLine("Insufficient funds.");
// //         }
// //     }
 
// //     public override void Deposit(decimal amount)
// //     {
// //         balance += amount;
// //         Console.WriteLine($"Deposited {amount}. New balance: {balance}");
// //     }
 
// //     public override void CheckBalance()
// //     {
// //         Console.WriteLine($"Current balance: {balance}");
// //     }
// // }
 
// // class Program
// // {
// //     static void Main()
// //     {
// //         ATM atm = new BankATM();
 
// //         atm.CheckBalance();
// //         atm.Deposit(500);
// //         atm.Withdraw(200);
// //         atm.CheckBalance();
// //     }
// // }
 

// //namespace CtoF
// //{
//    // class Demo
//    // {
//        // public void Calc(double c)
//       //  {
//       //      double f = ((9 * c) / 5) + 32;
//         //    Console.WriteLine("Fahrenheit value is " + f);
//        // }
//        // static void Main(string[] args)
//        // {
//             //double c;
//             //Console.WriteLine("Enter Centigrade value ");
//             //c = Convert.ToDouble(Console.ReadLine());
//            // Demo obj = new Demo();
//            //obj.Calc(c);

//         //}
//    // }
// // //}

// // namespace AbstractionExample
// // {
// //     // Abstract class defining the interface for any remote
// //     public abstract class RemoteControl
// //     {
// //         public abstract void PowerOn();
// //         public abstract void VolumeUp();
// //         public abstract void ChangeChannel(int channelNumber);

// //         public void PowerOff()
// //         {
// //             Console.WriteLine("TV turned off.");
// //         }
// //     }

// //     // Concrete class for Samsung TV
// //     public class SamsungRemote : RemoteControl
// //     {
// //         public override void PowerOn()
// //         {
// //             Console.WriteLine("Samsung TV is now ON.");
// //         }

// //         public override void VolumeUp()
// //         {
// //             Console.WriteLine("Samsung TV volume increased.");
// //         }

// //         public override void ChangeChannel(int channelNumber)
// //         {
// //             Console.WriteLine($"Samsung TV switched to channel {channelNumber}.");
// //         }
// //     }
// // //     class Program
// //     {
// //         static void Main(string[] args)
// //         {
// //             // Using Samsung remote
// //             RemoteControl samsung = new SamsungRemote();
// //             samsung.PowerOn();
// //             samsung.VolumeUp();
// //             samsung.ChangeChannel(5);
// //             samsung.PowerOff();

// //             Console.WriteLine();
// //  Console.ReadLine();
// //         }
// //     }
// // }
// using System;

// public class Dog
// {
//     string name;
//     string breed;
//     int age;
//     string color;
//     public Dog(string name, string breed, int age, string color)
//     {
//         this.name=name;
//         this.breed=breed;
//         this.age=age;
//         this.color=color;
//     }
//     public string GetName()
//     {
//         return name;
//     }
//     public string GetBreed()
//     {
//         return breed;
//     }
//     public int GetAge()
//     {
//         return age;
//     }
//     public string GetColor()
//     {
//         return color;
//     }
//     public override String ToString()
//     {
//         return"my name is : " + name +  
//               "\nmy breed is : " + breed +
//               "\nmy age is : " + age +
//               "\nmy color is : " + color;
//     }
//     public static void Main(string[] args)
//     {
//         Dog tuffy = new Dog("tuffy", "papillon", 5, "white");
//         Console.WriteLine(tuffy.ToString());
//             }
// }
// // Default constructor
// using System;

// class Geeks 
// {
//     // Initialize with default value
//     int num = 0;
  
//     // Initialize with an empty string
//     string name = "";

//     public Geeks()
//     {
//         Console.WriteLine("Constructor Called");
//     }

//     public static void Main()
//     {
//         // Invoke default constructor
//         Geeks geek1 = new Geeks();

//         // Display default values of fields
//         Console.WriteLine(geek1.name);
//         Console.WriteLine(geek1.num);
//     }
// }
// Parameterized Constructor
// using System;

// class Geek {
//     // store name value
//     String n;
    
//   	// store Id
//     int i;

//     // the values of passed arguments
//     // while object of that class created.
//     Geek(String n, int i)
//     {
//         this.n = n;
//         this.i = i;
//     }

//     public static void Main()
//     {
//         // It will invoke parameterized
//         Geek o = new Geek("GFG", 1);
//         Console.WriteLine("Name = " + o.n + " Id = " + o.i);
//     }
// }
// Copy constructor
// using System;

// class Geeks 
// {
//     private string month;
//     private int year;

//     // declaring Copy constructor
//     public Geeks(Geeks s)
//     {
//         month = s.month;
//         year = s.year;
//     }

//     // Instance constructor
//     public Geeks(string month, int year)
//     {
//         this.month = month;
//         this.year = year;
//     }

//     // Get details of Geeks
//     public string Details
//     {
//         get
//         {
//             return "Month: " + month.ToString()
//                 + "\nYear: " + year.ToString();
//         }
//     }

    
//     public static void Main()
//     {
//         // Create a new Geeks object.
//         Geeks g1 = new Geeks("June", 2018);

//         // here is g1 details is copied to g2.
//         Geeks g2 = new Geeks(g1);

//         Console.WriteLine(g2.Details);
//     }
// }
//Private constructor
// using System;

// public class Geeks 
// {
//     // private Constructor
//     private Geeks()
//     {
//         Console.WriteLine("from private constructor");
//     }

//     public static int count_geeks;

//     public static int geeks_Count()
//     {
//         return ++count_geeks;
//     }

//     public static void Main()
//     {
//         // If you uncomment the following
//         // statement, it will generate
//         // an error because the constructor
//         // is unaccessible:
//         // Geeks s = new Geeks(); // Error

//         Geeks.count_geeks = 99;

//         // Accessing without any
//         // instance of the class
//         Geeks.geeks_Count();

//         Console.WriteLine(Geeks.count_geeks);

//         // Accessing without any
//         // instance of the class
//         Geeks.geeks_Count();

//         Console.WriteLine(Geeks.count_geeks);
//     }
// }
// Static constructor
// using System;

// class Geeks 
// {
//     // It is invoked before the first
//     // instance constructor is run.
//     static Geeks()
//     {
//         Console.WriteLine("Static Constructor");
//     }

//     public Geeks(int i)
//     {
//         Console.WriteLine("Instance Constructor " + i);
//     }

//     public string geeks_detail(string name, int id)
//     {
//         return "Name: " + name + " id: " + id;
//     }

//     public static void Main()
//     {
//         // Here Both Static and instance
//         // constructors are invoked for
//         // first instance
//         Geeks obj = new Geeks(1);

//         Console.WriteLine(obj.geeks_detail("GFG", 1));

//         Geeks obj1 = new Geeks(2);

//         Console.WriteLine(
//             obj1.geeks_detail("GeeksforGeeks", 2));
//     }
// }
// Demonstration of Encapsulation
// using System;

// public class Geeks 
// {
//     // private variables declared
//     // can accessed by
//     // public methods of class
//     private String studentName;
//     private int studentAge;

//     public String Name
//     {
//         get { return studentName; }

//         set { studentName = value; }
//     }

//     // using accessors to get and
//     // set the value of studentAge
//     public int Age
//     {
//         get { return studentAge; }

//         set { studentAge = value; }
//     }
// }

// class GFG
// {
//     static public void Main()
//     {
//         Geeks obj = new Geeks();

//         // calls set accessor of the property Name,
//         // and pass value
//         obj.Name = "Ankita";

//         // calls set accessor of the property Age,
//         // and pass "21" as value of the
//         // standard field 'value'
//         obj.Age = 21;

//         // Displaying values
//         Console.WriteLine(" Name: " + obj.Name);
//         Console.WriteLine(" Age: " + obj.Age);
//     }
// // }
// using System;

// namespace DemoAbstraction
// {

// 	// abstract class
// 	abstract class Shape
// 	{

// 		// abstract method
//         // No direct access
// 		public abstract int area();
// 	}

// 	// square class inheriting
// 	// the Shape class
// 	class Square : Shape
// 	{

// 		// private data member
// 		private int side;

// 		// method of square class
// 		public Square(int x = 0)
// 		{
// 			side = x;
// 		}

// 		// overriding of the abstract method of Shape
// 		// class using the override keyword
// 		public override int area()
// 		{
// 			Console.Write("Area of Square: ");
// 			return (side * side);
// 		}
// 	}

// 	class Geeks
// 	{
// 		static void Main(string[] args)
// 		{

// 			// creating reference of Shape class
// 			// which refer to Square class instance
// 			Shape sh = new Square(4);

// 			// calling the method
// 			double result = sh.area();

// 			Console.WriteLine("{0}", result);

// 		}
// 	}
// }
// using System;
// //Interface
// public interface Student
// {
//     //Abstract method
//     void FavSub();
// }
// public class Geeky : Student
// {
// public void FavSub()
// {
//     Console.WriteLine("My favorite subject is C#");
// }
// }
// public class Geeks{
//     public static void Main()
//     {
//         Student obj=new Geeky();
//         obj.FavSub();
//     }
// // }
// using System;

// namespace AbstractioninCsharp
// {
//     // Abstract class = Abstraction layer
//     abstract class RemoteControl
//     {
//         // Abstract methods (only declaration, no implementation here)
//         public abstract void TurnOn();
//         public abstract void TurnOff();
//     }

//     // Concrete class implementing the abstraction
//     public class TV : RemoteControl
//     {
//         public override void TurnOn()
//         {
//             Console.WriteLine("TV is now ON.");
//             Actual_Implementation_TurnOn();
//         }

//         public override void TurnOff()
//         {
//             Console.WriteLine("TV is now OFF.");
//             Actual_Implementation_TurnOff();
//         }

//         // Private methods (implementation details hidden)
//         private void Actual_Implementation_TurnOn()
//         {
//             Console.WriteLine("Turning on the TV hardware...");
//         }

//         private void Actual_Implementation_TurnOff()
//         {
//             Console.WriteLine("Shutting down the TV hardware...");
//         }
//     }

//     class Program
//     {
//         static void Main(string[] args)
//         {
//             // Using abstraction: RemoteControl reference, TV object
//             RemoteControl remote = new TV();
//             remote.TurnOn();
//             remote.TurnOff();
//         }
//     }
// }
// using System;

// namespace AbstractioninCsharp
// {
//     public abstract class Remotecontrol
//     {
//         public abstract void TurnOn();
//         public abstract void TurnOff();
//     }
//     public class TV : Remotecontrol
//     {
//         public override void TurnOn()
//         {
//             Console.WriteLine("TV is now ON.");
//             Actual_Implementation_turnOn();
//         }

//         public override void TurnOff()
//         {
//             Console.WriteLine("TV is now OFF.");
//             Actual_Implementation_turnOff();
//         }

//         private void Actual_Implementation_turnOn()
//         {
//             Console.WriteLine("turn on the TV Implementation");
//         }

//         private void Actual_Implementation_turnOff()
//         {
//             Console.WriteLine("turn off the TV Implementation");
//         }
//     }

//     class Program
//     {
//         static void Main(string[] args)
//         {
//             Remotecontrol remote = new TV();
//             remote.TurnOn();
//             remote.TurnOff();
//         }
//     }
// }
// Demonstration of Inheritance
// using System;

// // Base class
// class GFG 
// {
//     // Data members
//     public string name;
//     public string subject;

//     public void readers(string name, string subject)
//     {
//         this.name = name;
//         this.subject = subject;
//         Console.WriteLine("Myself: " + name);
//         Console.WriteLine("My Favorite Subject is: " + subject);
//     }
// }

// // Inheriting the GFG class
// class GeeksforGeeks : GFG 
// {
//     // Constructor of derived class
//     public GeeksforGeeks()
//     {
//         Console.WriteLine("GeeksforGeeks");
//     }
// }

// class Geeks 
// {
//     static void Main(string[] args)
//     {
//         // Child class object
//         GeeksforGeeks g = new GeeksforGeeks();

//         // Calling the method of base class
//         // using the derived class object
//         g.readers("Geek", "C#");
//     }
// }
//FOR & FOREACH EXAMPLE FROM TEDDY SMITH
// string[] favoriteHairMetalBands=["Van Halen", "Dokken", "Great White"];
// for(var i=0; i< favoriteHairMetalBands.Length; i++)
// {
//     Console.WriteLine(favoriteHairMetalBands[i]);
// }
// foreach(var band in favoriteHairMetalBands)
// {
//     Console.WriteLine(band);
// }
// favoriteHairMetalBands.ToList().ForEach((i) => {
//     Console.WriteLine("ForEach: " + i);
// });
// Array.ForEach(favoriteHairMetalBands, e => Console.WriteLine("Array.ForEach: " + e));
// IF/ELSE
// var favoriteAuthor = "friedrich nietzche";
// if(favoriteAuthor == "friedrich nietzche")
// {
//     Console.WriteLine("You are probably Insane!");
// }
// if(2 > 1)
// {
//     Console.WriteLine("Two is greater than one!");
// }
// var golf = false;
// var running = true;
// if((running == false) && (golf == true))
// {
//     Console.WriteLine("Today was a Great day!");
// }
// else if((running == false) || (golf == true))
// {
//     Console.WriteLine("Today was a Decent Day!");
// }
// else
// {
//     Console.WriteLine("I did nothing.....!");
// }
//ENUM
// Console.WriteLine((int)Warning.CodeYellow);

// var status = Warning.CodeYellow;

// if(status == Warning.CodeYellow)
// {
// Console.WriteLine("CODE YELLOW");
// }



// enum Warning{
//     CodeRed,
//     CodeBlue,
//     CodeYellow
// }
//SWITCH STATEMENT & EXPRESSION
// var preHistoricFish = "Cockerelitte";

// // switch(preHistoricFish)
// // {
// //     case "Heliobatis":
// //     Console.WriteLine("Heliobatis !");
// //     break;
// //     case "Cockerelitte":
// //     Console.WriteLine("Cockerelitte !");
// //     break;
// //     default:
// //     Console.WriteLine("Nothing matches !");
// //     break;
// // }
// var result = preHistoricFish switch
// {
//     "Heliobatis" => "Heliobatis!",
//     "Cockerelitte" => "Cockerelitte!",
//     _=> "No match!"
// };

// Console.WriteLine("This is a " + result);

//WHILE LOOP
// using System;
// class Program{
//     static void Main()
//     {
//         Console.WriteLine("Please enter your target?");
//         int UserTarget = int.Parse(Console.ReadLine());
//         int Start=0;
//         while(Start <= UserTarget)
//         {
//             //Console.WriteLine(Start); 
//             Console.Write(Start + " "); It is used to come o/p in horizontal line
//             Start = Start + 2;
//         }
//     }
// }

//DO WHILE LOOP
// using System;
// class Program{
//     static void Main()
//     {
//          String UserChoice = ""; // or String UserChoice = string.Empty;
//          do{
//         Console.WriteLine("Please enter your target?");
//         int UserTarget = int.Parse(Console.ReadLine());
//         int Start = 0;
//         while(Start <= UserTarget)
//         {
//             Console.Write(Start + " ");
//             Start = Start + 2;
//         }
//         do
//         {
//             Console.WriteLine("\nDo you want to continue - Yes or No?");
//             UserChoice = Console.ReadLine();
//             if(UserChoice != "Yes" && UserChoice != "No")
//             {
//                 Console.WriteLine("Invalid choice - please say Yes or No");
//             }
//         }while(UserChoice != "Yes" && UserChoice != "No");
//     }while(UserChoice == Yes);
//     }
// }
// using System;
// class Program{
//     static void Main()
//     {
//         int x=1;
//         do{
//             Console.Write(x++ + " "); // or Console.WriteLine(x++);
//         }while(x <= 10);
//     }
// }

//ARRAY
// using System;
// class Program{
//     static void Main()
//     {
//     int[] arr = new int[5];
//     arr [0] = 10;
//     arr [1] = 20;
//     arr [2] = 30;
//     arr [3] = 40;
//     arr [4] = 50;
    // for(int i=0 ; i < 5 ; i++)
    // {
    //     Console.WriteLine(arr[i] + " ");
    // }
    // int i = 0;
    // while(i < 5)
    // {
    //     Console.WriteLine(arr[i] + " ");
    //     i++;
    // }
//     }
// }

/*W3 RESOURCE:*/
//PRINT HELLO
// using System;
// class Program{
//     static void Main()
//     {
//         Console.WriteLine("Hello");
//         Console.WriteLine("Swetha");
//             }
// }
//SUM OF TWO NUMBERS
// using System;
// class Program{
//     static void Main()
//     {
//         int a = 12;
//         int b = 6;
//         int c = a + b;
//         int d = a/b;
//         int m = a%b;
//         Console.WriteLine("Sum of a and b : " + c);
//         Console.WriteLine("Output : {0} + {1} = {2}", a, b, c);
//         Console.WriteLine("Division of a and b : " + d);
//         Console.WriteLine(m);
//     }
// }
//SPECIFIED OPERATIONS
// using System;
// class Program{
//     static void Main()
//     {
//         Console.WriteLine(-1+4*6);
//         Console.WriteLine((35+5)%7);
//         Console.WriteLine(14+-4*6/11);
//         Console.WriteLine(2+15/6*1-7%2);
//     }
// }
//SWAPPING OF TWO NUMBERS
// using System;
// class Prgarm{
//     static void Main(){
//         int number1, number2, temp;
//         Console.WriteLine("Input the First Number : ");
//         number1 = int.Parse(Console.ReadLine());
//         Console.WriteLine("Input the Second Number : ");
//         number2 = int.Parse(Console.ReadLine());
//         temp = number1;
//         number1 = number2;
//         number2 = temp;
//         Console.WriteLine("\nAfter Swapping :");
//         Console.WriteLine("First Number : " + number1);
//         Console.WriteLine("Second Number : " + number2);
//     }
// }
//MULTIPLY THREE NUMBERS
// using System;
// class Program{
//     static void Main(){
//         int num1, num2, num3;
//         Console.WriteLine("Input the first number to multiply :");
//         num1 = int.Parse(Console.ReadLine());
//         Console.WriteLine("Input the second number to multiply :");
//         num2 = int.Parse(Console.ReadLine());
//         Console.WriteLine("Input the three number to multiply :");
//         num3 = int.Parse(Console.ReadLine());
//         Console.WriteLine("Multiplication of num1,num2 and num3 = " + (num1*num2*num3));
//         int result = num1 * num2 * num3;
//          Console.WriteLine("Output: {0} x {1} x {2} = {3}", num1, num2, num3, result);
//     }
// }
//ARITHMETIC OPERATIONS
// using System;
// class Prgarm{
//     static void Main(){
//         int num1, num2;
//         Console.WriteLine("Input the first number :");
//         num1 = Convert.ToInt32(Console.ReadLine());
//         Console.WriteLine("Input the second number :");
//         num2 = Convert.ToInt32(Console.ReadLine());
//         Console.WriteLine("\nExpected Output :");
//         Console.WriteLine("{0} + {1} = {2}", num1, num2, num1 + num2);
//         Console.WriteLine("{0} - {1} = {2}", num1, num2, num1 - num2);
//         Console.WriteLine("{0} * {1} = {2}", num1, num2, num1 * num2);
//         Console.WriteLine("{0} / {1} = {2}", num1, num2, num1 / num2);
//         Console.WriteLine("{0} mod {1} = {2}", num1, num2, num1 % num2);
//             }
// }
//MULTIPLICATION TABLE
// using System;
// class Program{
//     static void Main()
//     {
//         int num;
//         int result;
//         Console.WriteLine("Enter the number :");
//         num = Convert.ToInt32(Console.ReadLine());
//         result = num * 1;
//         Console.WriteLine("The table is : {0} * {1} = {2}", num,1,result);
//         result = num * 2;
//         Console.WriteLine("             : {0} * {1} = {2}", num,2,result);
//         result = num * 3;
//         Console.WriteLine("             : {0} * {1} = {2}", num,3,result);
//         result = num * 4;
//         Console.WriteLine("             : {0} * {1} = {2}", num,4,result);
//         result = num * 5;
//         Console.WriteLine("             : {0} * {1} = {2}", num,5,result);
//         result = num * 6;
//         Console.WriteLine("             : {0} * {1} = {2}", num,6,result);
//         result = num * 7;
//         Console.WriteLine("             : {0} * {1} = {2}", num,7,result);
//         result = num * 8;
//         Console.WriteLine("             : {0} * {1} = {2}", num,8,result);
//         result = num * 9;
//         Console.WriteLine("             : {0} * {1} = {2}", num,9,result);
//         result = num * 10;
//         Console.WriteLine("             : {0} * {1} = {2}", num,10,result);
//     }
// }
//AVERAGE OF FOUR NUMBERS
// using System;
// class Program{
//     static void Main()
//     {
//       int num1, num2, num3, num4;
//         Console.WriteLine("Input the first number :");
//         num1 = Convert.ToInt32(Console.ReadLine());
//         Console.WriteLine("Input the second number :");
//         num2 = Convert.ToInt32(Console.ReadLine()); 
//          Console.WriteLine("Input the third number :");
//         num3 = Convert.ToInt32(Console.ReadLine());
//         Console.WriteLine("Input the fourth number :");
//         num4 = Convert.ToInt32(Console.ReadLine()); 
//         int result = (num1 + num2 + num3 + num4)/4;
//         Console.WriteLine("The average of {0}, {1}, {2}, {3} is: {4}", num1, num2, num3, num4, result);    
//     }
// }
//Specified Formula with Three Numbers

// using System;
    
//     public class Program{
        
//         static void Main(string[] args)
//         {
//         int x, y, z;
//         Console.WriteLine("Enter first number:");
//         x = Convert.ToInt32(Console.ReadLine());
//         Console.WriteLine("Enter second number:");
//         y = Convert.ToInt32(Console.ReadLine());
//         Console.WriteLine("Enter third number:");
//         z = Convert.ToInt32(Console.ReadLine());
//         Console.Write("Result of specified numbers {0}, {1} and {2} and (x+y)•z is {3} and x•y + y•z is {4}\n\n", x, y, z, ((x + y) * z), (x * y + y * z));
// }
// }
//METHODS
using System;

class Program  
{
    public static void Main()
    {
    //   Program p = new Program();
    //   p.EvenNumbers();
    Program.EvenNumbers(); //Program.EvenNumbers(30);
     Program P = new Program();
     int Sum = P.Add(10,20);
     Console.WriteLine("Sum is {0}", Sum);
    }
    public int Add(int FN, int LN)
    {
        return FN + LN;
    }

   // public void EvenNumbers()
   public static void EvenNumbers()  //public static void Main(Target)
    {
        int Start = 0;
        while(Start <= 20)  //while(Start <= Target)
        {
            Console.WriteLine(Start);
            Start = Start + 2;
        }
    }
}

