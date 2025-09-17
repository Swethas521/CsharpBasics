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
