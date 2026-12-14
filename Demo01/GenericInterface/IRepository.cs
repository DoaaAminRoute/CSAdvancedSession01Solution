using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericInterface
{
	internal interface IRepository<T> // Can Use As Input Or Output Invariance
	{
		void Add(T product);

		List<T> GetAll();
		T? GetById(int id);
		void Delete(int id);
	}
	
}
