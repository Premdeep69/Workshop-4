using System;

class Program
{
	static void Main(string[] args)
	{
		// -------------------------------
		//   PART 1: DayType Enum Logic
		// -------------------------------

		Console.Write("Enter a day: ");
		string day = Console.ReadLine().Trim().ToLower();

		DayType dayType;

		// Check for Weekend
		if (day == "friday" || day == "saturday")
		{
			dayType = DayType.Weekend;
		}
		else
		{
			dayType = DayType.Weekday;
		}

		Console.WriteLine("It is: " + dayType);


		// -------------------------------
		//   PART 2: Record Book
		// -------------------------------

		// Create first Book object
		BookRecord book1 = new BookRecord("C# Basics", "Premdeep Rai", 599.99);

		// Create second object using 'with' expression
		BookRecord book2 = book1 with
		{
			title = "Advanced C#",
			price = 799.50
		};

		// Print first object
		Console.WriteLine("\nBook 1 Details:");
		Console.WriteLine(book1);

		// Deconstruct second object into variables
		var (title, author, price) = book2;

		Console.WriteLine("\nBook 2 Deconstructed:");
		Console.WriteLine("Title: " + title);
		Console.WriteLine("Author: " + author);
		Console.WriteLine("Price: " + price);
	}
}
