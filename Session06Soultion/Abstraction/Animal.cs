using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session06Soultion.Abstraction
{
	internal abstract class Animal
	{
		public string Name { get; set; }
		public int Age { get; set; }
		public Animal(string name, int age)
		{
			Name = name;
			Age = age;
			
		}
		//make sound()
		public abstract string MakeSound();

		//Move()

		public virtual string Move() => "Moving";


		//getinfo()
		public string GetInfo()=>$"{Name} is {Age} years";
	}
}
