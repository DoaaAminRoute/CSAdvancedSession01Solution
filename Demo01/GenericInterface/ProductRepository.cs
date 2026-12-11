using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericInterface
{
	internal class ProductRepository : IRepository<Product>
	{
		private List<Product> products = new();
		public List<Product> GetAll() => products;
		public Product? GetById(int id) => products.Find(P => P.Id == id);

		public void Add(Product product) => products.Add(product);

		public void Delete(int id)
		{
			var product = GetById(id);

			if (product is null) return;

			products.Remove(product);
		}

	}
}
