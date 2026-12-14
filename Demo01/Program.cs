using Demo01.CovarianceAndContravariance;
using Demo01.CovarianceAndContravariance.Example_02;
using Demo01.StaticMemebers;
//using Demo01.GenericConstrains.BaseClass;

namespace Demo01
{

	internal class Program
	{

		static void Main(string[] args)
		{
			#region 0 Why Generics ?
			//Print<int>(10);
			//Print<double>(10.1);
			//Print<string>("Doaa");
			///// Compiler Can Enforce TypeSafety 
			#endregion

			#region 1. Genric Classes

			#region Example 01
			//Box<int> intBox = new Box<int>(45);
			//Box<string> stringBox = new Box<string>("Doaa");
			//Box<double> doubleBox = new Box<double>( 5.5); 
			#endregion

			#region Example 02
			////MyStack<int> stack = new MyStack<int>(5);

			////stack.Push(10);
			////stack.Push(20);
			////stack.Push(30);

			////Console.WriteLine($"Stack Count: {stack.Count}");

			////Console.WriteLine($"Peak : {stack.Peak()}");

			////Console.WriteLine($"Pop : {stack.Pop()}"); // 30

			////Console.WriteLine($"Pop : {stack.Pop()}"); // 20

			////Console.WriteLine($"Stack Count: {stack.Count}");


			//MyStack<Employee> employeesStack = new MyStack<Employee>(5);
			//employeesStack.Push(new Employee()); 
			#endregion

			#endregion

			#region 2. Multiple Type Parameter
			//Pair<int, string> pair01 = new Pair<int, string>(1, "One");
			//Pair<string, bool> pair02 = new("IsActive", true);

			//Console.WriteLine($"pair01 : {pair01}");
			//Console.WriteLine($"pair02 : {pair02}");

			//Triple<int, string, bool> triple = new Triple<int, string, bool>(1, "Is Active", true);
			//Console.WriteLine($"Triple: {triple}");
			//Console.WriteLine($"Triple: {triple.Frist}");
			//Console.WriteLine($"Triple: {triple.Second}");
			//Console.WriteLine($"Triple: {triple.Thrid}"); 
			#endregion

			#region 03 Genric Methods 

			#region Example 01
			//int a = 5, b = 8;

			//Console.WriteLine($"Before Swaping : a = {a}, b = {b}");

			//Utility.Swap<int>(ref a, ref b);

			//Console.WriteLine($"Before Swaping : a = {a}, b = {b}");

			//string name = "5", name02 = "8";

			//Utility.Swap<string>(ref name, ref name02); 
			#endregion

			#region Example 02
			//int[] numbers = { 1, 2, 3, 4, 5 };

			//Utility.PrintArray(numbers);

			//string[] names = { "Doaa", "Mariam", "Janna" };

			//Utility.PrintArray(names);

			//// InCase Generic Type "T" IS Decalred On MEthod Level Not in [Class, Struct, Interface]
			//// Compiler Can Detect Type Of Generic "T" Based On Method Input Prameter 
			#endregion

			#endregion

			#region 04 Generic Interface
			/// Product product01 = new Product(1, "Laptop", 5000);
			/// Product product02 = new Product(2, "Mouse", 200);
			/// Product product03 = new Product(3, "Keyboard", 500);
			/// 
			/// ProductRepository productRepository = new ProductRepository();
			/// productRepository.Add(product01);
			/// productRepository.Add(product02);
			/// productRepository.Add(product03);
			/// 
			/// List<Product> allProducts = productRepository.GetAll();
			/// 
			/// Console.WriteLine(allProducts.Count());
			/// 
			/// Product? secondProduct = productRepository.GetById(2);
			/// 
			/// Console.WriteLine(secondProduct);
			/// 
			/// productRepository.Delete(2);
			/// 
			/// Console.WriteLine(allProducts.Count()); 
			#endregion

			#region 05 Generinc Constraints
			/// Primary Constraint [0:1]
			/// 1. General Primary Constraint
			///    Class     => T Must Be Class
			///    Struct    => T Must Be struct
			///    notnull   => T Must be Not Nullable (C# 8.0)
			///    unmanaged => 
			///    Enum => T Must Be Enum (C# 7.3)
			/// 2. Special Primary Constraint (User-Defined Class (Except Sealed))
			///    Employee => T Must Be Employee Or Another Class Inheriting From Employee

			///Secondary Constraint (Intrface Constraint) [0:M]
			///IComparable<T>
			///T Must BE Class/Struct Implementing IComparable

			/// Parameterless Constructor Constraint [0:1]
			/// T must Be Datatype Having Accessable [Non-Private] Parameterless Constructor
			/// Till C# 12.0 Only One Constructor Constraint - - - > Parameterless Constructor
			/// Can't use new() [Constructor Constraint] With Struct [Special Primary Constraint]
			/// 


			#region Class , Struct
			//Container<int> intValue = new Container<int>(10);
			//Container<double> doubleValue = new Container<double>(10);
			//Container<string> stringValue = new Container<string>("Doaa");
			//Container<Product> produtcValue = new Container<Product>(new Product()); 
			#endregion

			#region Base Class
			//AnimalShelter<Dog> dogShelter = new();

			//dogShelter.Add(new Dog("Rex"));
			//dogShelter.Add(new Dog("Max"));

			//AnimalShelter<Cat> catShelter = new();
			//catShelter.Add(new Cat("MshMsh"));

			//dogShelter.MakeAllSpeak();
			//catShelter.MakeAllSpeak(); 
			#endregion

			#region Interface Constraint
			////int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

			////Console.WriteLine(Utility.FinMaxV01(numbers));

			//Product[] products =
			//{
			//	new() { Id = 1, Name ="Laptop", Price = 5000},
			//	new() { Id = 2, Name ="Mouse", Price = 100},
			//	new() { Id = 3, Name ="Keyboard", Price = 500},
			//	new() { Id = 4, Name ="Camera", Price = 700},
			//};

			//Product MaxProduct = Utility.FinMaxV02<Product>(products);

			//Console.WriteLine(MaxProduct); 
			#endregion

			#region new()
			//Factory<Product> productFactory = new Factory<Product>();
			//Product prod = productFactory.Create();
			//prod.Name = "LAptop";
			//Console.WriteLine($"Created: {prod}");


			//Factory<Person> personFactory = new Factory<Person>();
			//Person P01 = personFactory.Create();
			//P01.Name = "Ahmed";
			//P01.Age = 30;
			//Console.WriteLine($"Create : {P01}"); 
			#endregion
			#endregion

			#region 06 default Keyword

			//SafeList<int> safeList = new();
			//safeList.Add(10);
			//safeList.Add(20);
			//Console.WriteLine($"Index 0: {safeList.GetAt(0)}");
			//Console.WriteLine($"Index 5: {safeList.GetAt(5)} returns Default Value");

			#endregion

			#region 07 Covariance & Contravariance

			// Default ---> Invariance

			#region Example 01

			#region Covariance
			///// Covariance ---> Out
			//CatShelter catShelter = new CatShelter();
			//// IShelter<Cat> catShelter02 = catShelter;

			//IShelter<Animal> animalShelter = catShelter;

			//Animal animal = animalShelter.GetAnimal();

			//animalShelter.Treat(new Cat("C01"));
			//animalShelter.Treat(new Dog("D01")); 
			#endregion

			#region Contravariance
			//AnimalShelter animalShelter = new AnimalShelter();
			//// IShelter<Animal> animalShelter02 = animalShelter;

			//IShelter<Cat> catShelter = animalShelter;
			//IShelter<Dog> dogShelter = animalShelter;

			////Cat cat = catShelter.GetAnimal();

			//catShelter.Treat(new Cat("C01"));
			//dogShelter.Treat(new Dog("C01")); 
			#endregion

			#endregion

			#region Example 02

			#region Covariance
			//IProducer<Dog> dogProducer = new DogProducer();
			//IProducer<Animal> animalProducer = dogProducer;


			//Animal animal = animalProducer.Produce();
			//Console.WriteLine($"{animal.Name}"); 
			#endregion

			#region Contravariance
			//IConsumer<Animal> animalConsumer = new AnimalConsumer();
			//IConsumer<Dog> dogConsumer = animalConsumer; // Contravariance

			//dogConsumer.Consume(new Dog("Rex")); 
			#endregion


			#endregion

			#endregion

			#region 08 Static Memebers
			//// Each Type Parameter Creates A Sperated Static Field
			//Console.WriteLine(Counter<int>.Count); // 0
			//Counter<int>.Increment();
			//Counter<int>.Increment();
			//Counter<int>.Increment();
			//Console.WriteLine(Counter<int>.Count); // 3

			//Counter<string>.Increment();

			//Console.WriteLine(Counter<int>.Count); // 4 
			#endregion




		}
	}
}
