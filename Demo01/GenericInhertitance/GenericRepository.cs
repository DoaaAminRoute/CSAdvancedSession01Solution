using Demo01.GenericInterface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericInhertitance
{
	internal class GenericRepository<T> : IRepository<T> where T : class
	{
		List<T> _List = [];

		public void Add(T entity)
		{
			_List.Add(entity);
		}

		public List<T> GetAll()
		{
			return _List;
		}
	}
}
