using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session06Soultion.PartialClasses
{
	internal partial class Order : Test02
	{
		public partial int OnOrderCreated()
		{
			return 0;
		}
	}
}
