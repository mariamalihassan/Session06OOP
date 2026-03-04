using Session06Soultion.Abstraction;
using Session06Soultion.ObjectCopying;
using Session06Soultion.PartialClasses;
using System.Text;

namespace Session06Soultion
{
    internal class Program
    {
        static void Main(string[] args)
        {
			#region Part 01 Object Coping 

			#region  Reference Copy (Not a real copy)
			//Person person01 = new Person("mariam",26,new Address("Cairo","Egypt"));
			//Person person02 = person01;//both variable refere to same object

			//Console.WriteLine($"Person01 {person01}");
			//Console.WriteLine($"Person02 {person02}");
			//person02.Name = "Ahmed";
			//Console.WriteLine("After change");

			//Console.WriteLine($"Person01 {person01}");
			//Console.WriteLine($"Person02 {person02}");


			#endregion

			#region Shallow Copy 
			//Person person01 = new Person("mariam",26,new Address("Cairo","Egypt"));
			//Person shallowcopy= person01.ShallowCopy();

			//Console.WriteLine(person01);
			//Console.WriteLine(shallowcopy);

			//Console.WriteLine("=============================");
			//shallowcopy.Name = "Ahmed";
			//Console.WriteLine("after change name");
			//Console.WriteLine(person01);
			//Console.WriteLine(shallowcopy);
			//Console.WriteLine("=============================");
			//shallowcopy.Address.City = "Alex";
			//Console.WriteLine("after change city");
			//Console.WriteLine(person01);
			//Console.WriteLine(shallowcopy);






			#endregion

			#region Deep Copy 
			//Person person01 = new Person("mariam",26,new Address("Cairo","Egypt"));
			//Person deepCopy = person01.DeepCopy();
			//Console.WriteLine(person01);
			//Console.WriteLine(deepCopy);
			//deepCopy.Name = "ahmed";
			//Console.WriteLine("after change");
			//Console.WriteLine(person01);
			//Console.WriteLine(deepCopy);

			//deepCopy.Address.City = "Alex";
			//Console.WriteLine("after change city");
			//Console.WriteLine(person01);
			//Console.WriteLine(deepCopy);




			#endregion

			#region ICloneable Interface

			#region Example 01
			//int[] number01 = { 1, 2, 3, 4, 5 };
			//int[] number02 = (int[]) number01.Clone();
			//Console.WriteLine(number01[0]);
			//Console.WriteLine(number02[0]);
			//number02[0] = 100;
			//Console.WriteLine("after change");
			//Console.WriteLine(number01[0]);
			//Console.WriteLine(number02[0]);

			//string[] names01 = { "mariam", "ali" };//{123,456}
			//string[] names02 = (string[])names01.Clone();//{789,1011}
			//Console.WriteLine(names01[0]);
			//Console.WriteLine(names02[0]);
			//names02[0] = "ahmed";
			//Console.WriteLine("after change");
			//Console.WriteLine(names01[0]);
			//Console.WriteLine(names02[0]);

			//StringBuilder[] names01= {new StringBuilder("mariam"),new StringBuilder("ali") };
			//StringBuilder[] names02 = (StringBuilder[])names01.Clone();
			//Console.WriteLine(names01[0]);
			//Console.WriteLine(names02[0]);
			//names02[0].Append("ahmed");
			//Console.WriteLine("after change");
			//Console.WriteLine(names01[0]);
			//Console.WriteLine(names02[0]);




			#endregion

			#region Example 02

			//Employee emp01 = new Employee(10,"mohamed", new Department(2,"hr"));
			//Employee emp02 =(Employee) emp01.Clone();
			//Console.WriteLine(emp01);
			//Console.WriteLine(emp02);
			//emp02.Id = 100;
			//emp02.Name = "mona";
			//emp02.Dept.Name = "it";
			//Console.WriteLine("after change");
			//Console.WriteLine(emp01);
			//Console.WriteLine(emp02);


			#endregion

			#endregion

			#endregion
			#region Abstarct Class 

			//circle -[color -Radius] ,Permeter(), Display()
			//Rectangle -[color -width-height] Area(), Permeter (), Dispaly()

			//Shape shape= new Shape();//invalid
			//Circle circle = new Circle(5);
			//circle.Color = "Red";
			//Console.WriteLine(circle.Area());
			//Console.WriteLine(circle.Primeter());
			//circle.Display();

			//Rectangle rectangle = new Rectangle(5,10);
			//Console.WriteLine(rectangle.Area());
			//Console.WriteLine(rectangle.Primeter());
			//rectangle.Display();




			#endregion

			#region Abstract Class — Polymorphism

			//Shape[] shapes =
			//{
			//	new Circle(3),
			//	new Rectangle(4,5),
			//	new Circle(9)
			//};
			//double totalarea = 0;
			//foreach(Shape shape in shapes)
			//{
			//	Console.WriteLine($"{shape.GetType().Name} , Area ={shape.Area()}");
			//	totalarea += shape.Area();
			//}
			//Console.WriteLine($"totalArea = {totalarea}");

			#endregion

			#region Abstract Class — All Member Types

			//Dog animal01 = new Dog("Roky", 5);
			//Cat animal02 = new Cat("cat01",2);
			//DefineAnimal(animal01);
			//DefineAnimal(animal02);

			#endregion

			#region Partial Class 
			//Employee emp01 = new Employee(1, "mariam", "it", 500);
			//Console.WriteLine(emp01.Id);
			//emp01.DisplayInfo();

			#endregion

			#region Partial Method 

			Order order = new Order(10,"Iphone",30000);
			order.OnOrderCreated();



			#endregion

			#region  Extension Methods

			#region Example 01


			#endregion

			#region Example 02


			#endregion

			#region Example 03



			#endregion

			#endregion
		}

		public static void DefineAnimal(Animal animal)
		{
			Console.WriteLine($"{animal.GetType().Name}");
			Console.WriteLine($"Name= {animal.Name}");
			Console.WriteLine($"Age ={animal.Age}");
			Console.WriteLine($"Sound {animal.MakeSound()}");
			Console.WriteLine($"Move {animal.Move()}");
			Console.WriteLine($"Info {animal.GetInfo()}");



		}
	}
}
