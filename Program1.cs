using System;

class Program
{
    static void Main()
    {
        // Show the opening message for the shipping program
        Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

        // Request the package weight from the user
        Console.WriteLine("Please enter the package weight:");
        decimal packageWeight = Convert.ToDecimal(Console.ReadLine());

        // Stop the program if the package is heavier than the allowed limit
        if (packageWeight > 50)
        {
            Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
            return;
        }

        // Request the package width
        Console.WriteLine("Please enter the package width:");
        decimal packageWidth = Convert.ToDecimal(Console.ReadLine());

        // Request the package height
        Console.WriteLine("Please enter the package height:");
        decimal packageHeight = Convert.ToDecimal(Console.ReadLine());

        // Request the package length
        Console.WriteLine("Please enter the package length:");
        decimal packageLength = Convert.ToDecimal(Console.ReadLine());

        // Add all dimensions together and stop if the package is too large
        decimal totalSize = packageWidth + packageHeight + packageLength;

        if (totalSize > 50)
        {
            Console.WriteLine("Package too big to be shipped via Package Express.");
            return;
        }

        // Apply the required formula to calculate the shipping cost
        decimal shippingCost = (packageWidth * packageHeight * packageLength * packageWeight) / 100;

        // Display the shipping cost as a dollar amount with two decimal places
        Console.WriteLine("Your estimated total for shipping this package is: $" + shippingCost.ToString("F2"));

        // Print the closing message
        Console.WriteLine("Thank you!");
    }
}