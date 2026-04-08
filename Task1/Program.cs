using System;
using System.Collections.Generic;
using System.Text;

namespace Task1
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1 - Сжать строку");
            Console.WriteLine("2 - Распаковать строку");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            Console.Write("Введите строку: ");
            string input = Console.ReadLine();

            string result = "";

            if (choice == "1")
            {
                if (!IsAllLowerCaseLatin(input))
                {
                    Console.WriteLine("Ошибка: строка должна содержать только маленькие латинские буквы (a-z)");
                    return;
                }
                result = Compress(input);
                Console.WriteLine($"Сжатая строка: {result}");
            }
            else if (choice == "2")
            {
                if (!IsValidCompressedFormat(input))
                {
                    Console.WriteLine("Ошибка: неверный формат сжатой строки");
                    Console.WriteLine("Правильный формат: буква, затем опционально число (>=2), и буквы не должны повторяться подряд");
                    return;
                }
                result = Decompress(input);
                Console.WriteLine($"Распакованная строка: {result}");
            }
            else
            {
                Console.WriteLine("Неверный выбор");
            }
        }
        public static bool IsValidCompressedFormat(string input)
        {
            if (string.IsNullOrEmpty(input)) return false;

            int i = 0;
            HashSet<char> seenLetters = new HashSet<char>();

            while (i < input.Length)
            {
                if (input[i] < 'a' || input[i] > 'z')
                    return false;

                char currentLetter = input[i];

                if (seenLetters.Contains(currentLetter))
                    return false;

                seenLetters.Add(currentLetter);
                i++;

                int number = 0;
                bool hasNumber = false;
                while (i < input.Length && char.IsDigit(input[i]))
                {
                    hasNumber = true;
                    number = number * 10 + (input[i] - '0');
                    i++;
                }
                if (hasNumber && number < 2)
                    return false;
                if (i < input.Length && input[i] == currentLetter)
                    return false;
            }
            return true;
        }
        public static bool IsAllLowerCaseLatin(string ss)
        {
            if (string.IsNullOrEmpty(ss)) return false;

            foreach (char c in ss)
            {
                if (c < 'a' || c > 'z')
                    return false;
            }
            return true;
        }

        // Компрессия
        public static string Compress(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";

            StringBuilder result = new StringBuilder();
            int count = 1;

            for (int i = 0; i < input.Length; i++)
            {
                if (i + 1 < input.Length && input[i] == input[i + 1])
                {
                    count++;
                }
                else
                {
                    result.Append(input[i]);
                    if (count > 1)
                    {
                        result.Append(count);
                    }
                    count = 1;
                }
            }
            return result.ToString();
        }

        // Декомпрессия
        public static string Decompress(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";

            StringBuilder result = new StringBuilder();

            for (int i = 0; i < input.Length; i++)
            {
                char currentChar = input[i];
                if (currentChar >= 'a' && currentChar <= 'z')
                {
                    int numberStart = i + 1;
                    int count = 1;
                    if (numberStart < input.Length && char.IsDigit(input[numberStart]))
                    {
                        int j = numberStart;
                        while (j < input.Length && char.IsDigit(input[j]))
                        {
                            j++;
                        }

                        string numberStr = input.Substring(numberStart, j - numberStart);
                        count = int.Parse(numberStr);
                        i = j - 1;
                    }
                    result.Append(currentChar, count);
                }
            }
            return result.ToString();
        }
    }
}