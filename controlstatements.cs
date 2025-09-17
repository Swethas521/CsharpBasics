// using System;
// class Statement{
//     public static void Main(string[] args)
//     {
//         int x = 1, y = 2;
//         if((x + y) <= 3 && (x != y))
//         Console.WriteLine("Condition is true");
//         else
//         Console.WriteLine("false");
//     }
// }

//WORDPATTERN FOR SAKSOFT
// using System;
// public class Pattern
// {
//     public static void Main()
//     {
//         Console.WriteLine("\nDisplay the word 'SAKSOFT':\n");
//         for (int row = 0; row <= 6; row++)
//         {
//             // ----- S ----- //
//             for (int col = 0; col <= 6; col++)
//             {
//                 if (((row == 0 || row == 3 || row == 6) && col > 1 && col < 5) || (col == 1 && (row == 1 || row == 2 || row == 6)) || (col == 5 && (row == 0 || row == 4 || row == 5)))
//                     Console.Write("*");
//                 else
//                     Console.Write(" ");
//             }
//             Console.Write("   ");
//             // ----- A ----- //
//             for (int col = 0; col <= 6; col++)
//             {
//                 if (((col == 1 || col == 5) && row != 0) || ((row == 0 || row == 3) && (col > 1 && col < 5)))
//                     Console.Write("*");
//                 else
//                     Console.Write(" ");
//             }
//             Console.Write("   ");
//             // ----- K ----- //
//             for (int col = 0; col <= 6; col++)
//             {
//                 if (col == 1 || (row + col == 6 && col > 1) || (row - col == 0 && col > 1))
//                     Console.Write("*");
//                 else
//                     Console.Write(" ");
//             }
//             Console.Write("   ");
//             // ----- S ----- //
//             for (int col = 0; col <= 6; col++)
//             {
//                 if (((row == 0 || row == 3 || row == 6) && col > 1 && col < 5) || (col == 1 && (row == 1 || row == 2 || row == 6)) || (col == 5 && (row == 0 || row == 4 || row == 5)))
//                     Console.Write("*");
//                 else
//                     Console.Write(" ");
//             }
//             Console.Write("   ");
//             // ----- O ----- //
//             for (int col = 0; col <= 6; col++)
//             {
//                 if ((row == 0 || row == 6) && col > 1 && col < 5 || (col == 1 || col == 5) && row > 0 && row < 6)
//                     Console.Write("*");
//                 else
//                     Console.Write(" ");
//             }
//             Console.Write("   ");
//             // ----- F ----- //
//             for (int col = 0; col <= 6; col++)
//             {
//                 if (col == 0 || row == 0 || row == 3)
//                     Console.Write("*");
//                 else
//                     Console.Write(" ");
//             }
//             Console.Write("   ");
//             // ----- T ----- //
//             for (int col = 0; col <= 6; col++)
//             {
//                 if (row == 0 || col == 3)
//                     Console.Write("*");
//                 else
//                     Console.Write(" ");
//             }
//             Console.WriteLine(); 
//         }
//     }
// }
//SWITCH STATEMENT
// using System;
// class Statement{
//     static void Main()
//     {
//         Console.WriteLine("Enter a number:");
//         int num = int.Parse(Console.ReadLine());
//         switch(num)
//         {
//             case 10:
//             Console.WriteLine("Your number is 10");
//             break;
//             case 20:
//             Console.WriteLine("Your number is 20");
//             break;
//             case 30:
//             Console.WriteLine("Your number is 30");
//             break;
//             case 40:
//             Console.WriteLine("Your number is 40");
//             break;
//             default:
//             Console.WriteLine("your number is not 10, 20, 30 & 40");
//             break;
//         }
//     }
// }