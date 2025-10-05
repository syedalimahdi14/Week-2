using System;

public class Program
{
    // Goal: Extend the calculator to loop until the user quits. 
    // Keep TryParse validation and the divide-by-zero guard.
    public static void Main(string[] args)
    {
        Console.WriteLine("=== Calculator ===");

        // A looped calculator. Continues to accept choices until the user quits.
        // We use a 'while (true)' loop and 'break' statement to exit when the 'Q' option is chosen.
        while (true)
        {
            // Display the menu of available operations.
            Console.WriteLine("\n--- Choose Operation ---");
            Console.WriteLine("1) Add  2) Sub  3) Mul  4) Div  Q) Quit");
            Console.WriteLine("------------------------");

            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            // 1. Check for the Quit command immediately.
            if (string.IsNullOrWhiteSpace(choice) ||
                choice.Equals("Q", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Goodbye.");
                break; // Exit the while loop and end the program.
            }

            double a, b;

            // 2. Read operand A safely.
            Console.Write("A: ");
            if (!double.TryParse(Console.ReadLine(), out a))
            {
                Console.WriteLine("Bad A (not a number). Returning to menu.");
                continue; // Skip the rest of this iteration and prompt the menu again.
            }

            // 3. Read operand B safely.
            Console.Write("B: ");
            if (!double.TryParse(Console.ReadLine(), out b))
            {
                Console.WriteLine("Bad B (not a number). Returning to menu.");
                continue; // Skip the rest of this iteration and prompt the menu again.
            }

            // 4. Perform the calculation based on the user's choice.
            double result;

            switch (choice.Trim())
            {
                case "1": // Add
                    result = a + b;
                    break;
                case "2": // Subtract
                    result = a - b;
                    break;
                case "3": // Multiply
                    result = a * b;
                    break;
                case "4": // Divide
                    // Handle division by zero edge case.
                    if (b == 0)
                    {
                        Console.WriteLine("Cannot divide by zero. Returning to menu.");
                        continue; // Skip the calculation and prompt the menu again.
                    }
                    result = a / b;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Returning to menu.");
                    continue; // Skip calculation and prompt the menu again.
            }

            // 5. Print the formatted result before restarting the loop.
            // "F2" formats the result to two decimal places.
            Console.WriteLine($"Result = {result:F2}");
        }
    }
}