using System.Security.Cryptography;
using System.Xml.Linq;

namespace WorkingWithStringsBonus
{
	public class Program
	{
		private static void Main()
		{
			Console.WriteLine("Enter you first and last name: ");
			string names = Console.ReadLine();

			while (!IsValidName(names))
			{
				Console.WriteLine("Please enter valid first and last name!");
				names = Console.ReadLine();
			}

			string[] nameParts = names.Split(' ', StringSplitOptions.RemoveEmptyEntries);

			while (nameParts.Length < 2)
			{
				Console.WriteLine("Please enter first and last name!");
				names = Console.ReadLine();
				while (!IsValidName(names))
				{
					Console.WriteLine("Please enter valid first and last name!");
					names = Console.ReadLine();
				}

				nameParts = names.Split(' ', StringSplitOptions.RemoveEmptyEntries);
			}

			string firstName = nameParts[0];
			string lastName = nameParts[1];

			CreateCodeName(firstName, lastName);
		}

		private static bool IsValidName(string? names)
		{
			foreach (var ch in names)
			{
				if (!char.IsLetter(ch) && ch != ' ')
				{
					return false;
				}
			}
			return true;
		}

		private static void CreateCodeName(string firstName, string lastName)
		{
			//Take the first 2 letters of the first name.
			//Change the position of the 2 letters(the second becomes first and vice versa), example ‘ab’->’ba’
			string firstTwo = firstName.Substring(0, 2);
			string swappedFirst = $"{firstTwo[1]}{firstTwo[0]}";

			//Take the last 3 letters of the last name.
			//Change the positions of the first and third letter, example: “sad” -> “das”.
			string lastThree = lastName.Substring(lastName.Length - 3);
			string swappedLast = $"{lastThree[2]}{lastThree[1]}{lastThree[0]}";

			//Concatenate both results from 2. and 4.
			//Convert the result to uppercase.
			string text = string.Concat(swappedFirst, swappedLast).ToUpper();

			Console.WriteLine(text);
			//Bonus** Shift each letter 3 letters to the right, example:
			//“ANI” -> “DQL”
			//if it happens that the letter is X, Y or Z -> start from the beginning of the alphabet
			//“ZORO” -> “CRUR”
		}
	}
}