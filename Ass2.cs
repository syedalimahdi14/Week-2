using System;
using System.Linq; // Required for using Array.Max and Array.Min later

public class Program
{
    // Goal: Read N marks (0-100); reject invalid entries, then print min/max/avg 
    // and a simple asterisks chart relative to the minimum value.
    public static void Main(string[] args)
    {
        int n; // Stores the number of marks the user wants to enter.

        // 1. Read N (positive integer) with validation.
        while (true)
        {
            Console.Write("How many marks (N): ");
            string? s = Console.ReadLine();

            // Try to parse 's' into 'n', and check if it's a positive number.
            if (int.TryParse(s, out n) && n > 0)
            {
                break; // Valid N received, exit the loop.
            }

            Console.WriteLine("Enter a positive whole number.");
        }

        // Initialize an array to store the N marks.
        int[] marks = new int[n];

        // 2. Read N marks (0-100) and compute sum, min, and max.
        long sum = 0; // Use long for sum to avoid overflow, though unlikely with 100 marks.
        int min = int.MaxValue; // Initialize min to the largest possible value.
        int max = int.MinValue; // Initialize max to the smallest possible value.

        for (int i = 0; i < n; i++)
        {
            // Inner loop continues indefinitely until a valid mark (0-100) is entered.
            while (true)
            {
                Console.Write($"Mark #{i + 1} (0..100): ");
                string s = Console.ReadLine();

                // Attempt to parse 's' into 'm', and check if it's within the 0-100 range.
                if (int.TryParse(s, out int m) && m >= 0 && m <= 100)
                {
                    marks[i] = m;
                    sum += m;

                    // Update min and max values
                    if (m < min)
                    {
                        min = m;
                    }
                    if (m > max)
                    {
                        max = m;
                    }

                    break; // Valid mark received, exit the inner loop.
                }

                Console.WriteLine("Invalid mark. Enter between 0..100.");
            }
        }

        // 3. Compute the average. The division must use double math.
        double avg = (double)sum / n; // Cast sum to double before division.

        // 4. Display the summary statistics.
        Console.WriteLine($"\n--- Summary ({n} marks) ---");
        Console.WriteLine($"Min: {min}, Max: {max}, Avg: {avg:F2}");
        Console.WriteLine("---------------------------------");

        // 5. Display the normalization chart.
        // The chart is relative to the minimum mark (min).
        Console.WriteLine($"Chart (each '*' = 1 point above Min: {min}):");

        for (int i = 0; i < n; i++)
        {
            // Calculate the number of stars: current mark minus the lowest mark.
            // This normalizes all grades relative to the minimum.
            int stars = marks[i] - min;

            // Safety guard: stars should never be negative if logic is correct, but it's good practice.
            if (stars < 0) stars = 0;

            // Build the string of asterisks.
            string asteriskChart = new string('*', stars);

            // Display the mark index, the value, and the chart.
            // Using F2 for the mark value to align with the sample format, although the marks are integers.
            Console.WriteLine($"M{i + 1} ({marks[i]}): {asteriskChart}");
        }
    }
}