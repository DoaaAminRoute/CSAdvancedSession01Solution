using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericClass
{
	internal class MyStack<T>
	{
		private T[] items; // NULL
		private int top; // 0
		public int Count => top;

		public MyStack(int capacity) // 2
		{
			items = new T[capacity];
			top = 0;
		}

		#region Methods

		// Push: Push Add New Item Top
		// Push New Item At Index 0
		// Push New Item At Index 1
		// Push New Item At Index 2   // Invalid

		public void Push(T item)
		{
			if (top < items.Length)
				items[top++] = item;
			
		}

		// POP : Remove Last Item And Return It
		// 1
		// 2
		// 3


		// 3    ---> Top 3, index 2
		// 2    ---> Top 2, index 1
		// 1	---> Top 1, index 0
		//  Top ---> 0

		public T? Pop()
		{
			if (top > 0)
				return items[--top];

			return default;
		}


		// Peak : Retirive Last Item From The Top Without Removing It

		public T? Peak()
		{
			if (top > 0)
				return items[top - 1];
			return default;
		}


		#endregion
	}
}
