using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericInhertitance
{
	internal class IntList : MyList<int>
	{
		public int Sum()
		{
			int sum = 0;

			foreach (int item in items)
				sum += item;

			return sum;
		}
	}
}
