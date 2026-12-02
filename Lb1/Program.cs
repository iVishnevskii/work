using System;

using System;

namespace Lb1
{
	/// <summary>
	/// Главный класс программы.
	/// </summary>
	public class Program
	{
		/// <summary>
		/// Точка входа в программу.
		/// </summary>
		/// <param name="args">Аргументы командной строки.</param>
		private static void Main(string[] args)
		{
			// Создаем экземпляр класса Person через конструктор
			Person person = new Person("Иван", "Иванов", 25, Gender.Male);

			// Выводим данные на экран
			Console.WriteLine("Данные о человеке:");
			Console.WriteLine($"Имя: {person.FirstName}");
			Console.WriteLine($"Фамилия: {person.LastName}");
			Console.WriteLine($"Возраст: {person.Age}");
			Console.WriteLine($"Пол: {person.Gender}");

			// Благодаря методу ToString() в классе Person, 
			// мы можем вывести всего человека одной строкой:
			Console.WriteLine(person.ToString());
			// или просто Console.WriteLine(person);
		}
	}
}