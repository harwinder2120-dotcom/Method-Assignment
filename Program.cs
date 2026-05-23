// Calling Methods Assignment
// Author: Harwinder
// Description: Demonstrates calling methods from another class
// and performing math operations on user input.

using System;

class Program
{
    static void Main()
    {
        // Create an instance of the MathOperations class
        // so we can call its methods.
        MathOperations mathOps = new MathOperations();

        // Ask the user for a number to perform math operations on.
        Console.WriteLine("Enter a number to perform math operations on:");
        int userNumber = Convert.ToInt32(Console.ReadLine());

        // Call the AddTen method and display the result.
        int result1 = mathOps.AddTen(userNumber);
        Console.WriteLine($"Adding 10: {result1}");

        // Call the MultiplyByFive method and display the result.
        int result2 = mathOps.MultiplyByFive(userNumber);
        Console.WriteLine($"Multiplying by 5: {result2}");

        // Call the SubtractThree method and display the result.
        int result3 = mathOps.SubtractThree(userNumber);
        Console.WriteLine($"Subtracting 3: {result3}");

        // Pause the console so the user can read the results.
        Console.WriteLine("\nPress Enter to exit.");
        Console.ReadLine();
    }
}
