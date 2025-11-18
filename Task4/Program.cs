using System;

class Program
{
	static void Main(string[] args)
	{
		// 1. Create object using default constructor
		Player p1 = new Player();

		// Print field values of default object (will be default values)
		Console.WriteLine("\nPlayer 1 Details:");
		Console.WriteLine("Name: " + p1.playerName);
		Console.WriteLine("Level: " + p1.level);
		Console.WriteLine("Health: " + p1.health);

		// 2. Create object using parameterized constructor
		Player p2 = new Player("WarriorX", 5, 100);

		// Print field values of parameterized object
		Console.WriteLine("\nPlayer 2 Details:");
		Console.WriteLine("Name: " + p2.playerName);
		Console.WriteLine("Level: " + p2.level);
		Console.WriteLine("Health: " + p2.health);
	}
}
