using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session06Soultion.PartialClasses
{
	internal partial class Employee
	{
		
		public void DisplayInfo()
		{
			Console.WriteLine($"{Name}, {Salary} {Department}");
		}

	}
}
