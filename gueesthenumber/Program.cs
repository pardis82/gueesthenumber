using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gueesthenumber
{
    internal class Program
    {
        //
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int number = rnd.Next(1,11);
            
            Console.Write("Can you guess the number between 1-10? ");
            if (int.TryParse(Console.ReadLine(), out int guess) && guess>=1 && guess<=10)
            {
                Console.WriteLine($"your guess was:{guess}");
            }
            else { Console.WriteLine("enter an integer between 1-10"); }

            while (guess != number)
            {
                Console.Write("Guess Again: ");
                if (int.TryParse(Console.ReadLine(), out guess) && guess >= 1 && guess <= 10)
                {
                    Console.WriteLine($"your guess was:{guess}");
                }
                else { Console.WriteLine("enter an integer between 1-10"); }
            }
            Console.WriteLine("Congrats your guess was right! ");
            
                
               
            

        }
    }
}
