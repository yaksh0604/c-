using System;

class pro1
{
	static void Main()
	{
		int a = 10 , b = 20;
		
		Console.WriteLine("before swapping:");
		Console.WriteLine("a = " + a);
		Console.WriteLine("b = " + b);
		
		a = a + b;
		b = a - b;
		a = a - b;
		
		Console.WriteLine("after swapping:");
		Console.WriteLine("a=" + a);
		Console.WriteLine("b=" + b);
		

		
	}
}