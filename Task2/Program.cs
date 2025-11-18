using System;

class Program
{
	static void Main(string[] args)
	{
		// Create object of Calculator
		Calculator calc = new Calculator();

		// Call PrintWelcome()
		calc.PrintWelcome();

		// Call Add()
		int sum = calc.Add(5, 10);

		// Call Multiply() with one argument (uses default value 1)
		int product1 = calc.Multiply(7);

		// Call Multiply() with two arguments
		int product2 = calc.Multiply(6, 4);

		// Print outputs
		Console.WriteLine("Addition Result: " + sum);
		Console.WriteLine("Multiplication 1 (default parameter): " + product1);
		Console.WriteLine("Multiplication 2: " + product2);
	}
}
