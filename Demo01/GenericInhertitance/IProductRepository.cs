using Demo01.GenericInterface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericInhertitance
{
	internal interface IProductRepository : IRepository<Product>
	{
		int Remove(Product product);
	}
}
