using System;
class pro5
{
	static void Main()
	{
		int a=10 , b=20 , c=30;
		
		if(a>b)
		{
			if(a<c)
			{
				Console.WriteLine("largest=" + a);
				
			}
			else
			{
				Console.WriteLine("largest=" + c);

			}
		}
		else
		{
			if(b>c)
			{
				Console.WriteLine("largest=" + b);

			}
			else
			{
				Console.WriteLine("largest=" + c);

			}
		}
	}
}