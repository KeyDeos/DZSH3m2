using System.Globalization;
using System.Text.RegularExpressions;

namespace DZSH3m2;

public class NumberBaseCalculator
{
     public void Run()
        {
            Console.WriteLine();
            Console.WriteLine("Выберите направление перевода:");
            Console.WriteLine("  1 — десятичная -> двоичная");
            Console.WriteLine("  2 — двоичная -> десятичная");
            Console.WriteLine("  3 — десятичная -> шестнадцатеричная");
            Console.WriteLine("  4 — шестнадцатеричная -> десятичная");
            Console.Write("> ");

            string choice = Console.ReadLine()?.Trim();

            try
            {
                switch (choice)
                {
                    case "1":
                        int dec = ReadInt("Введите десятичное число: ");
                        Console.WriteLine("Результат: " + Convert.ToString(dec, 2));
                        break;

                    case "2":
                        string bin = ReadNumber("Введите двоичное число (только 0 и 1): ", @"^[01]+$");
                        Console.WriteLine("Результат: " + Convert.ToInt32(bin, 2));
                        break;

                    case "3":
                        int dec2 = ReadInt("Введите десятичное число: ");
                        Console.WriteLine("Результат: " + Convert.ToString(dec2, 16).ToUpper());
                        break;

                    case "4":
                        string hex = ReadNumber("Введите шестнадцатеричное число (0-9, A-F): ",
                                                @"^[0-9A-Fa-f]+$");
                        Console.WriteLine("Результат: " + Convert.ToInt32(hex, 16));
                        break;

                    default:
                        Console.WriteLine("Направление не выбрано.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: некорректный ввод — это не число в указанной системе счисления.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: число выходит за границы диапазона типа int " +
                                  $"({int.MinValue}..{int.MaxValue}).");
            }
        }

        // Читает десятичное число; при ошибке или переполнении бросает исключение
        private static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            string s = Console.ReadLine()?.Trim() ?? "";
            return int.Parse(s, CultureInfo.InvariantCulture); 
        }

       
        private static string ReadNumber(string prompt, string allowedPattern)
        {
            Console.Write(prompt);
            string s = Console.ReadLine()?.Trim() ?? "";

            if (s.Length == 0 || !Regex.IsMatch(s, allowedPattern))
                throw new FormatException();

            return s;
        }
}