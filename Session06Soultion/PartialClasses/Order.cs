using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session06Soultion.PartialClasses
{
	internal partial class Order : Test
	{
		public Order(int id, string product, decimal amount)
		{
			Id = id;
			Product = product;
			Amount = amount;
			OnOrderCreated();
		}

		public int Id {  get; set; }
		public string Product {  get; set; }
		public decimal Amount { get; set; }

		 public  partial int OnOrderCreated();
	}
}
