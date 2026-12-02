using System;

namespace Lb1
{
	/// <summary>
	/// Главный класс программы
	/// </summary>
	public class Program
	{
		/// <summary>
		/// Точка входа в программу
		/// </summary>
		/// <param name="args">Аргументы командной строки </param>
		private static void Main(string[] args)
		{
			// 1. Создаем экземпляр нашего списка
			PersonList list = new PersonList();

			// 2. Создаем несколько человек
			Person p1 = new Person("Иван", "Иванов", 25, Gender.Male);
			Person p2 = new Person("Анна", "Смирнова", 30, Gender.Female);
			Person p3 = new Person("Петр", "Петров", 40, Gender.Male);

			// 3. Добавляем их в список
			list.Add(p1);
			list.Add(p2);
			list.Add(p3);
			Console.WriteLine($"Добавлено элементов. Текущее количество: {list.Count}");
			Console.WriteLine("Текущий список:");
			list.PrintAll(); // Выводим весь список

			// 4. Ищем элемент по индексу (GetAt)
			Console.WriteLine("\nПолучаем элемент с индексом 1 (GetAt):");
			Console.WriteLine($"  {list.GetAt(1)}");

			// 5. Ищем индекс элемента (IndexOf)
			int indexOfPetr = list.IndexOf(p3);
			Console.WriteLine($"\nИндекс Петра в списке (IndexOf): {indexOfPetr}");

			// 6. Удаляем элемент по объекту (Remove)
			Console.WriteLine("\nУдаляем Анну (Remove)...");
			list.Remove(p2);
			Console.WriteLine($"Осталось элементов: {list.Count}");
			Console.WriteLine("Текущий список:");
			list.PrintAll();

			// 7. Удаляем по индексу (RemoveAt)
			Console.WriteLine("\nУдаляем элемент по индексу 0 (RemoveAt)...");
			list.RemoveAt(0);
			Console.WriteLine($"Осталось элементов: {list.Count}");
			Console.WriteLine("Текущий список:");
			list.PrintAll();

			// 8. Очищаем список (Clear)
			Console.WriteLine("\nОчищаем список (Clear)...");
			list.Clear();
			Console.WriteLine($"Осталось элементов: {list.Count}");
			Console.WriteLine("Текущий список:");
			list.PrintAll();
		}
	}
}