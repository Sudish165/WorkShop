// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        // Step 1: Create a DateTime variable representing your birthdate
        DateTime birthDate = new DateTime(2003, 6, 15); // Example: June 15, 2003

        // Step 2: Create another DateTime variable for the current date and time
        DateTime currentDate = DateTime.Now;

        // Step 3: Calculate your age using TimeSpan
        TimeSpan ageSpan = currentDate - birthDate;
        int ageInYears = (int)(ageSpan.Days / 365.25); // Approximation accounting for leap years

        // Step 4: Print birthdate, current date, and age
        Console.WriteLine("=== Date and Age Calculation ===");
        Console.WriteLine($"Birthdate: {birthDate.ToShortDateString()}");
        Console.WriteLine($"Current Date: {currentDate}");
        Console.WriteLine($"Age: {ageInYears} years");

        // Step 5: Add 10 days to birthdate
        DateTime newDate = birthDate.AddDays(10);
        Console.WriteLine($"\nBirthdate + 10 days: {newDate.ToShortDateString()}");
    }
}

