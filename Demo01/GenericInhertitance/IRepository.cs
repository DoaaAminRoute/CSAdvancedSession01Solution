using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericInhertitance
{
	internal interface IRepository<T> where T : class
	{
		void Add(T entity);
		List<T> GetAll();
	}
}
