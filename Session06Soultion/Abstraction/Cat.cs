using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session06Soultion.Abstraction
{
	internal class Cat : Animal
	{
		public Cat(string name , int age) : base(name , age) { }
		
		public override string MakeSound() => "Meaw";
		public override string Move() => "Walking";
		

	}
}
