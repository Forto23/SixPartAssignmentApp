using System;
using System.Collections.Generic; // Needed for List<string>

namespace SixPartAssignmentApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Part 1: Welcome message
            Console.WriteLine("Part 1: Welcome to the Six-Part Assignment!");
            Console.WriteLine();

            // Part 2: String array
            string[] fruits = { "Apple", "Banana", "Cherry", "Date" };
            Console.WriteLine("Part 2: Fruits Array");
            Console.WriteLine($"The second fruit is: {fruits[1]}"); // Banana
            Console.WriteLine();

            // Part 3: Integer array
            int[] numbers = { 10, 20, 30, 40, 50 };
            Console.WriteLine("Part 3: Numbers Array");
            Console.WriteLine($"The fourth number is: {numbers[3]}"); // 40
            Console.WriteLine();

            // Part 4: User input
            Console.WriteLine("Part 4: User Input");
            Console.Write("Enter your name: ");
            string userName = Console.ReadLine();
            Console.WriteLine($"Hello, {userName}!");
            Console.WriteLine();

            // Part 5: List of strings
            List<string> colors = new List<string> { "Red", "Green", "Blue", "Yellow" };
            Console.WriteLine("Part 5: Colors List");
            Console.WriteLine($"The first color is: {colors[0]}"); // Red
            Console.WriteLine();

            // Part 6: Loop numbers
            Console.WriteLine("Part 6: Loop through numbers array");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"Index {i} = {numbers[i]}");
            }

            Console.WriteLine("\nAssignment Complete. Press any key to exit...");
            Console.ReadKey();
        }
    }
}


