using System;

class Program
{
	static void Main(string[] args)
	{
		// Create two Student objects
		Student s1 = new Student();
		Student s2 = new Student();

		// Assign values to instance fields for object 1
		s1.Name = "Premdeep";
		s1.Age = 20;
		s1.Address = "Dharan";

		// Assign values to instance fields for object 2
		s2.Name = "Rita";
		s2.Age = 19;
		s2.Address = "Dharan";

		// Display values of object 1
		Console.WriteLine("Student 1 Details:");
		Console.WriteLine("Name: " + s1.Name);
		Console.WriteLine("Age: " + s1.Age);
		Console.WriteLine("Address: " + s1.Address);

		// Display values of object 2
		Console.WriteLine("\nStudent 2 Details:");
		Console.WriteLine("Name: " + s2.Name);
		Console.WriteLine("Age: " + s2.Age);
		Console.WriteLine("Address: " + s2.Address);

		// Print static field
		Console.WriteLine("\nSchool Name: " + Student.SchoolName);
	}
}
