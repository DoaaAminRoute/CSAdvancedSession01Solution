using System;
using System.Collections.Generic;
using System.Text;

namespace Demo01.GenericConstrains.BaseClass
{
	internal class AnimalShelter<T> where T : Animal
	{
		private List<T> animals = new();

		public void Add(T animal) => animals.Add(animal);

		public void MakeAllSpeak()
		{
			foreach(T animal in animals)
				Console.WriteLine($"... {animal.Name} : {animal.Speak()}");
		}
	}
}
