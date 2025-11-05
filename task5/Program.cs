using System;

class DateTimeExample
{
    public void DisplayDateTimeDetails()
    {
        // Step 1: Create a DateTime variable representing your birthdate
        DateTime birthDate = new DateTime(2003, 5, 15); // (Year, Month, Day)

        // Step 2: Create another DateTime variable representing the current date and time
        DateTime currentDate = DateTime.Now;

        // Step 3: Calculate the age using TimeSpan
        TimeSpan ageSpan = currentDate - birthDate; // Difference between two dates
        int ageInYears = (int)(ageSpan.TotalDays / 365.25); // Convert days to years approximately

        // Step 4: Print birthdate, current date, and age
        Console.WriteLine($"Birthdate: {birthDate.ToShortDateString()}");
        Console.WriteLine($"Current Date: {currentDate.ToShortDateString()}");
        Console.WriteLine($"Your Age: {ageInYears} years");

        // Step 5: Add 10 days to the birthdate
        DateTime newDate = birthDate.AddDays(10);
        Console.WriteLine($"Birthdate after adding 10 days: {newDate.ToShortDateString()}");
    }
}
