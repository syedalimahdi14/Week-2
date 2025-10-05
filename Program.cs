using System;

public class Program
{
    // Goal: Read three numbers with double.TryParse, compute an average using double math;
    // display an average using Console.WriteLine with two decimals.
    public static void Main(string[] args)
    {
        // 1. Initialize an array to store the three numbers as doubles.
        double[] values = new double[3];

        // 2. Loop exactly three times to read the three required numbers.
        for (int i = 0; i < values.Length; i++)
        {
            // Inner loop continues indefinitely until valid input is received.
            while (true)
            {
                // Prompt the user for the current number (1, 2, or 3).
                Console.Write($"Enter number #{i + 1}: ");
                string? s = Console.ReadLine();

                // Attempt to parse the input string 's' into a double 'n'.
                // If successful, 'n' contains the parsed number and the method returns true.
                if (double.TryParse(s, out double n))
                {
                    // Valid number entered. Store it in the array.
                    values[i] = n;
                    // Break out of the inner while loop to proceed to the next number slot (i++).
                    break;
                }
                else
                {
                    // Invalid number entered (e.g., "abc", "1.2.3"). Prompt for retry.
                    Console.WriteLine("Invalid number. Try again.");
                }
            }
        }

        // 3. Compute the sum of the numbers.
        double sum = 0;
        foreach (double val in values)
        {
            sum += val;
        }

        // 4. Compute the average using double arithmetic for fractional precision.
        // We use 'values.Length' (which is 3) for the divisor.
        double average = sum / values.Length;

        // 5. Display the average, formatted to exactly two decimal places using the "F2" format specifier.
        Console.WriteLine($"\n--- Calculation Result ---");
        Console.WriteLine($"Average = {average:F2}");
        Console.WriteLine($"--------------------------");
    }
}