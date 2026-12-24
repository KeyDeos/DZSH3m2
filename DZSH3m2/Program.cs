using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DZSH3m2
{
    internal class Program
    {
        private static void Main()
        {
            // Чтобы русские буквы корректно отображались в консоли Windows
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== DZSH3m2: домашнее задание ===");
                Console.WriteLine("1 — Задание 1. Калькулятор систем счисления");
                Console.WriteLine("2 — Задание 2. Слово -> цифра");
                Console.WriteLine("3 — Задание 3. Класс «Заграничный паспорт»");
                Console.WriteLine("4 — Задание 4. Логическое выражение");
                Console.WriteLine("0 — Выход");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine()?.Trim();

                try
                {
                    switch (choice)
                    {
                        case "1": new NumberBaseCalculator().Run(); break;
                        case "2": DigitWordConverter.Run(); break;
                        case "3": ForeignPassportDemo.Run(); break;
                        case "4": LogicalExpressionEvaluator.Run(); break;
                        case "0": return;
                        default: Console.WriteLine("Нет такого пункта меню."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }
            }
        }

    }
} 