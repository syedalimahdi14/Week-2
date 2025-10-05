using System;

public class Program
{
    // Goal: Single-run calculator demonstrating menu, parsing, arithmetic, and error handling.
    public static void Main(string[] args)
    {
        // Display the menu of available operations.
        Console.WriteLine("\n--- Mini Calculator ---");
        Console.WriteLine("Choose:");
        Console.WriteLine("1) Add");
        Console.WriteLine("2) Sub");
        Console.WriteLine("3) Mul");
        Console.WriteLine("4) Div");
        Console.WriteLine("Q) Quit");
        Console.WriteLine("-----------------------");

        // 1. Read the user's choice.
        Console.Write("Choice: ");
        string choice = Console.ReadLine();

        // Check for quit command first.
        if (string.IsNullOrWhiteSpace(choice) || choice.Equals("Q", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Goodbye.");
            return; // Exit the program
        }

        // Variable to hold the final result, initialized to 0.0.
        double result = 0.0;

        // Variables to hold the two operands.
        double a;
        double b;

        // 2. Read operand A safely.
        Console.Write("Enter operand A: ");
        if (!double.TryParse(Console.ReadLine(), out a))
        {
            Console.WriteLine("Bad A (not a number).");
            return;
        }

        // 3. Read operand B safely.
        Console.Write("Enter operand B: ");
        if (!double.TryParse(Console.ReadLine(), out b))
        {
            Console.WriteLine("Bad B (not a number).");
            return;
        }

        // 4. Perform the calculation based on the user's choice.
        // We use a switch statement to handle the different cases.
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
                    Console.WriteLine("Cannot divide by zero.");
                    return; // Exit if division by zero is attempted
                }
                result = a / b;
                break;
            default:
                Console.WriteLine("Invalid choice. Please select 1, 2, 3, 4, or Q.");
                return; // Exit if an invalid operation is selected
        }

        // 5. Print the formatted result.
        // The "{result:F2}" formatting ensures the output is displayed with two decimal places.
        Console.WriteLine($"\nResult = {result:F2}");
    }
}