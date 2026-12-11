using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Demo01.GenericMethods
{
	internal class Utility
	{
		public static void Swap<T>(ref T a, ref T b)
		{
			T temp = a;
			a = b;
			b = temp;
		}


		// Non - Generic Method
		// Generic Method
		public static void PrintArray<T>(T[] items)
		{
			//foreach(T item in  items)
			//	Console.WriteLine(item);

			Console.WriteLine($"[{string.Join(", ", items)}]");
		}


		// INumbers

		public static T FinMaxV02<T>(T[] items) where T : IComparable<T>
		{
			T max = items[0];

			foreach (T item in items)
			{
				if (item.CompareTo(max) > 0)
					max = item;
			}

			return max;
		}
		public static T FinMaxV01<T>(T[] items) where T : INumber<T>
		{
			T max = items[0];

			foreach (T item in items)
			{
				if (item > max)
					max = item;
			}

			return max;
		}


	}
}
