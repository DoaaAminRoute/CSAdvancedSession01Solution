using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.MultipleTypeParameters
{
	internal class Pair<T1, T2>
	{
		public Pair(T1 frist, T2 second)
		{
			Frist = frist;
			Second = second;
		}

		public T1 Frist { get; set; }
		public T2 Second { get; set; }

		public override string ToString() => $"({Frist}, {Second})";
	}
}
