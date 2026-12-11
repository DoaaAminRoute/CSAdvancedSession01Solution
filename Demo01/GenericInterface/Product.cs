using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericInterface
{
	// Model Class Represent Data On Data Base
	internal class Product : IComparable<Product>
	{
		public Product()
		{
			
		}
		public Product(int id, string name, decimal price)
		{
			Id = id;
			Name = name;
			Price = price;
		}

		public int Id { get; set; }
		public string Name { get; set; }
		public decimal Price { get; set; }

		public int CompareTo(Product? other)
		{
			// this.Price > other.Price  ---> +ve
			// this.Price < other.Price  ---> -ve
			// this.Price = other.Price  ---> 0

			if (other is null || this.Price > other.Price) return 1;
			else if (this.Price < other.Price) return -1;
			else return 0;

		}

		public override string ToString() => $"{Id} - {Name} - {Price:c}";
	}
}
