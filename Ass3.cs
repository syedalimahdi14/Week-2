using System;
using System.Linq; // Not strictly needed for the logic in the image, but useful for modern C#

public class Program
{
    // Goal: Read full name and city; print initials, name length, and a simple ID string. 
    // Demonstrates string splitting, trimming, casing, and validation.
    public static void Main(string[] args)
    {
        // 1. Read input for Full Name and City.
        Console.Write("Full name: ");
        string fullName = Console.ReadLine();

        Console.Write("City: ");
        string cityIn = Console.ReadLine();

        // 2. Input Validation: Check if both name and city are provided.
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(cityIn))
        {
            Console.WriteLine("Both name and city are required.");
            return; // Exit the program if input is missing.
        }

        // 3. Trim inputs to remove leading/trailing whitespace.
        string trimmedFullName = fullName.Trim();
        string trimmedCity = cityIn.Trim();

        // 4. Split the name by whitespace to extract parts (words/tokens).
        // StringSplitOptions.RemoveEmptyEntries ensures no empty strings are created from multiple spaces.
        string[] parts = trimmedFullName.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        // 5. Compute Initials.
        char firstInitial = ' ';
        char lastInitial = ' ';
        string initialsString = "";

        if (parts.Length > 0)
        {
            // First token's first character, converted to upper case.
            firstInitial = char.ToUpperInvariant(parts[0][0]);
        }

        if (parts.Length > 1)
        {
            // Last token's first character, converted to upper case.
            lastInitial = char.ToUpperInvariant(parts[parts.Length - 1][0]);

            // Format initials as (F.L.) if both are available.
            initialsString = $"({firstInitial}.{lastInitial}.)";
        }
        else
        {
            // If only one name part is present (e.g., "Sana"), the placeholder logic is 
            // slightly different from the image's explicit ' -- ' check, but we'll 
            // use the logic from the image for simplicity. 
            // If there's only one word, we only use the first initial.
            initialsString = $"({firstInitial}.)";
            lastInitial = '-'; // Placeholder for the ID generation logic below.
        }

        // 6. Compute name length (including spaces between words).
        int nameLength = trimmedFullName.Length;

        // 7. Generate the Simple ID.
        // ID Format: CITY_INITIALS_LEN (e.g., LAHORE_SK_9)

        // City part: Convert to upper case.
        string cityPart = trimmedCity.ToUpperInvariant();

        // Initials part: Use the first initial and the last initial (or '-' if only one part).
        string initialsPart = $"{char.ToUpperInvariant(firstInitial)}{char.ToUpperInvariant(lastInitial)}";

        // Length part: The length of the trimmed full name.
        string lengthPart = nameLength.ToString();

        // Combine all parts with underscores.
        string simpleID = $"{cityPart}{initialsPart}{lengthPart}";


        // 8. Display Output.
        Console.WriteLine("\n--- Output ---");
        // Print the greeting/summary line:
        Console.WriteLine($"Hello, {trimmedFullName} {initialsString} from {trimmedCity}");

        // Print Name Length:
        Console.WriteLine($"Name length: {nameLength}");

        // Print the generated ID:
        Console.WriteLine($"ID: {simpleID}");
        Console.WriteLine("----------------");
    }
}