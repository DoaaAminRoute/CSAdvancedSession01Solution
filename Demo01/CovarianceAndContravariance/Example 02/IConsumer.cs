using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.CovarianceAndContravariance.Example_02
{
	internal interface IConsumer<in T> where T : Animal
	{
		void Consume(T item);
	}
}
