using System;

namespace MethodClassAssignment
{
    // Create a class called MathOperations
    public class MathOperations
    {
        // Create a void method that takes two integers as parameters
        public void DoMath(int num1, int num2)
        {
            // Perform a math operation on the first integer (e.g., multiply by 2)
            int result = num1 * 2;

            // Display the result of the operation on the first integer
            Console.WriteLine("Result of operation on the first number: " + result);

            // Display the second integer directly
            Console.WriteLine("Second number passed in: " + num2);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Instantiate the class MathOperations
            MathOperations mathOps = new MathOperations();

            // Call the DoMath method, passing in two numbers (positional arguments)
            mathOps.DoMath(5, 10);

            // Call the DoMath method again, but specify parameters by name
            mathOps.DoMath(num1: 7, num2: 20);

            // Keep console window open until a key is pressed
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
