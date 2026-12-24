using System.Globalization;
using System.Text.RegularExpressions;

namespace DZSH3m2;

public class LogicalExpressionEvaluator
{
    // Целое число (возможно со знаком минус), оператор, целое число
    private static readonly Regex Pattern =
        new(@"^\s*(-?\d+)\s*(<=|>=|==|!=|<|>)\s*(-?\d+)\s*$");

    public static void Run()
    {
        Console.WriteLine();
        Console.Write("Введите выражение (например 3>2): ");
        string input = Console.ReadLine() ?? "";

        try
        {
            Console.WriteLine("Результат: " + Evaluate(input));
        }
        catch (FormatException ex)
        {
            Console.WriteLine("Ошибка ввода: " + ex.Message);
        }
        catch (OverflowException)
        {
            Console.WriteLine("Ошибка: число выходит за границы диапазона типа int.");
        }
    }

    public static bool Evaluate(string input)
    {
        Match m = Pattern.Match(input ?? "");

        if (!m.Success)
            throw new FormatException(
                "Выражение должно состоять из двух целых чисел и одного оператора: <, >, <=, >=, ==, !=.");

        int left = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
        string op = m.Groups[2].Value;
        int right = int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture);

        switch (op)
        {
            case "<": return left < right;
            case ">": return left > right;
            case "<=": return left <= right;
            case ">=": return left >= right;
            case "==": return left == right;
            case "!=": return left != right;
            default:
                throw new FormatException("Неизвестный оператор: " + op);
        }
    }
}
