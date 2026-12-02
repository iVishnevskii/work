using Lb1;
using System;

namespace Lab1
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
			// Создаем два независимых списка
			PersonList list1 = new PersonList();
			PersonList list2 = new PersonList();

			Person p1 = new Person("Иван", "Иванов", 25, Gender.Male);
			Person p2 = new Person("Анна", "Смирнова", 30, Gender.Female);
			Person p3 = new Person("Петр", "Петров", 40, Gender.Male);

			Person p4 = new Person("Мария", "Сидорова", 22, Gender.Female);
			Person p5 = new Person("Алексей", "Кузнецов", 35, Gender.Male);
			Person p6 = new Person("Ольга", "Попова", 28, Gender.Female);

			// Заполняем первый список
			list1.Add(p1);
			list1.Add(p2);
			list1.Add(p3);

			// Заполняем второй список
			list2.Add(p4);
			list2.Add(p5);
			list2.Add(p6);

			// Выводим исходное содержимое обоих списков
			Console.WriteLine("Исходные данные");
			Console.WriteLine("Список 1:");
			list1.PrintAll();

			Console.WriteLine("\nСписок 2:");
			list2.PrintAll();
			WaitForKey();

			// Добавляем нового человека в конец первого списка
			Console.WriteLine("\nДобавление в первый список");
			Person p7 = new Person("Сергей", "Новиков", 45, Gender.Male);
			list1.Add(p7);
			list1.PrintAll();
			WaitForKey();

			// Копируем второго человека из первого списка в конец второго
			Console.WriteLine("\nКопирование человека");

			// Получаем второго человека (индекс 1)
			Person personToCopy = list1.GetAt(1);
			list2.Add(personToCopy);

			Console.WriteLine($"Скопирован: {personToCopy.LastName}");
			Console.WriteLine("Список 1:");
			list1.PrintAll();

			Console.WriteLine("\nСписок 2:");
			list2.PrintAll();
			Console.WriteLine("Человек присутствует в обоих списках.");
			WaitForKey();

			// Удаляем второго человека из первого списка
			Console.WriteLine("\nУдаление из первого списка");

			// Удаляем того же человека, которого скопировали
			list1.RemoveAt(1);

			Console.WriteLine("Список 1:");
			list1.PrintAll();

			Console.WriteLine("\nСписок 2:");
			list2.PrintAll();
			Console.WriteLine("Во втором списке человек остался.");
			WaitForKey();

			// Очищаем второй список
			Console.WriteLine("\nОчистка второго списка");
			list2.Clear();
			Console.WriteLine("Список 2:");
			list2.PrintAll();

			Console.WriteLine("\nСписок 1:");
			list1.PrintAll();
			WaitForKey();
		}

		/// <summary>
		/// Ожидает нажатия любой клавиши для перехода к следующему шагу.
		/// </summary>
		private static void WaitForKey()
		{
			Console.WriteLine("\nНажмите любую клавишу...");
			Console.ReadKey(true);
			Console.WriteLine();
		}
	}
}