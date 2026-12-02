using System;
using System.Collections.Generic;
using System.Text;

namespace Lb1
{
	/// <summary>
	/// Представляет данные о человеке.
	/// </summary>
	public sealed class Person
	{
		/// <summary>
		/// Возвращает имя человека.
		/// </summary>
		public string FirstName { get; }

		/// <summary>
		/// Возвращает фамилию человека.
		/// </summary>
		public string LastName { get; }

		/// <summary>
		/// Возвращает возраст человека.
		/// </summary>
		public int Age { get; }

		/// <summary>
		/// Возвращает пол человека.
		/// </summary>
		public Gender Gender { get; }

		/// <summary>
		/// Инициализирует новый экземпляр класса <see cref="Person"/>.
		/// </summary>
		/// <param name="firstName">Имя человека. Не может быть пустым или null.</param>
		/// <param name="lastName">Фамилия человека. Не может быть пустым или null.</param>
		/// <param name="age">Возраст человека. Не может быть отрицательным.</param>
		/// <param name="gender">Пол человека.</param>
		/// <exception cref="ArgumentNullException">Выбрасывается, если имя или фамилия равны null.</exception>
		/// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если возраст меньше нуля.</exception>
		public Person(string firstName, string lastName, int age, Gender gender)
		{
			if (firstName == null)
			{
				throw new ArgumentNullException(nameof(firstName));
			}

			if (lastName == null)
			{
				throw new ArgumentNullException(nameof(lastName));
			}

			if (age < 0 || age > 150)
			{
				throw new ArgumentOutOfRangeException(nameof(age), "Возраст должен быть в диапазоне от 0 до 150 лет.");
			}

			this.FirstName = firstName;
			this.LastName = lastName;
			this.Age = age;
			this.Gender = gender;
		}

		/// <summary>
		/// Возвращает строковое представление человека.
		/// </summary>
		/// <returns>Строка, содержащая фамилию, имя, возраст и пол.</returns>
		public override string ToString()
		{
			return $"{this.LastName} {this.FirstName}, Возраст: {this.Age}, Пол: {this.Gender}";
		}
	}
}
