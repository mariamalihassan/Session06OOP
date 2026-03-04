using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session06Soultion.Abstraction
{
	internal class Circle : Shape
	{
		public Circle(double radius)
		{
			Radius = radius;
			
		}
		public double Radius { get; set; }
		public override double Area()=>Math.PI*Radius*Radius;
	

		public override double Primeter()=>2*Math.PI*Radius;
		
	}
}
