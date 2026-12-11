using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.MultipleTypeParameters
{
	internal class Triple<T1, T2, T3>
	{
		public Triple(T1 frist, T2 second, T3 thrid)
		{
			Frist = frist;
			Second = second;
			Thrid = thrid;
		}

		public T1 Frist { get; set; }
		public T2 Second { get; set; }
		public T3 Thrid { get; set; }

		public override string ToString() => $"({Frist}, {Second}, {Thrid})";
	}
}
