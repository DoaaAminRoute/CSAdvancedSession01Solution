using Demo01.GenericInterface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericInhertitance
{
	internal class ProductRepository : GenericRepository<Product>, IProductRepository
	{
		// Add
		// Get All From GenericRepository
		public int Remove(Product product)
		{
			throw new NotImplementedException();
		}
	}

	class Customer
	{

	}

	class CustomerRepository : GenericRepository<Customer>
	{
		
	}
}
