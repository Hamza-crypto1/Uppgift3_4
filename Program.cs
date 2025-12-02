using System;
namespace Uppgift3_4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur många minuter är din låt");
            int min = int.Parse(Console.ReadLine());
            Console.WriteLine("Skriv hur många sekunder din låt är");
            int sec = int.Parse(Console.ReadLine());
            if (min >= 4)
            {
                Console.WriteLine("Låten kan inte spelas");
            }
            else if (min == 4 && sec >= 20)
            {
                Console.WriteLine("då kan inte låten spelas");
            }
            else
            {
                Console.WriteLine("Låten kan spelas");
            }
        }
    }
}