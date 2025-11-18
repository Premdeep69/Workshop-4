using System;

class Program
{
	static void Main(string[] args)
	{
		// Create object
		ParameterDemo demo = new ParameterDemo();

		// 1. Calling Increase(ref int)
		int value = 20;
		demo.Increase(ref value);
		Console.WriteLine("After Increase: " + value);

		// 2. Calling GetFullName(out string)
		demo.GetFullName(out string myName);
		Console.WriteLine("Full Name: " + myName);

		// 3. Calling SumAll(params int[])
		int total = demo.SumAll(5, 10, 20, 30);
		Console.WriteLine("Sum of all numbers: " + total);
	}
}
