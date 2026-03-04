using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session06Soultion.ObjectCopying
{
	internal class Department
	{
		public int Id {  get; set; }
		public string Name { get; set; }
		public Department(int id, string name)
		{
			Id = id;
			Name = name;
			
		}
		public override string ToString()
		{
			return $"{Id} {Name}";
		}

		public Department Clone()=> new Department(Id, Name);
	}
}
