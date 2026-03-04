using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session06Soultion.ObjectCopying
{
	internal class Person
	{
		public string Name { get; set; }
		public int Age { get; set; }
		public Address Address { get; set; }

		public Person(string name, int age, Address address)
		{
			Name = name;
			Age = age;
			Address = address;
			
		}
		public Person ShallowCopy()
		{
			return (Person)this.MemberwiseClone();
		}

		public Person DeepCopy()
		{
			return new Person(Name, Age, Address.Clone());
		}

		public override string ToString()
		{
			return $"Name={Name} Age ={Age} Address ={Address}";
		}
	}
}
