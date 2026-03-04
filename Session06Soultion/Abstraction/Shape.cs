using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session06Soultion.Abstraction
{
	//new Shape() //invalid
	internal abstract class Shape
	{
		public string Color { get; set; } = "Black";
		public void Display()
		{
			Console.WriteLine($"Color :{Color}");
		}

		public abstract double Area();
		public abstract double Primeter();
	}
}
