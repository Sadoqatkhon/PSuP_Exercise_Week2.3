using System;

namespace PSuP_Exercises_Week2._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter random number between 1 and 1000: ");
            int userNumber = int.Parse(Console.ReadLine());
            

            MatchRandoms(userNumber);

        }

        static Random random = new Random(); // create one object, not multiple times in a loop
        static int RandomNum()
        {
                       
            return random.Next(1, 1001);
        }

        static void MatchRandoms(int userNumber)
        {
            int counter = 0;
            int generated;

            do
            {
                generated = RandomNum();
                counter++;

            } while (userNumber != generated);

            Console.WriteLine($"\nMatch found.The number was {generated}.");

            Console.WriteLine($"Attempts required: {counter} ");


        }
    }
}
