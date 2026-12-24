namespace DZSH3m2;

public class DigitWordConverter
{
    private static readonly Dictionary<string, int> Words = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ноль"] = 0,
        ["один"] = 1,
        ["два"] = 2,
        ["три"] = 3,
        ["четыре"] = 4,
        ["пять"] = 5,
        ["шесть"] = 6,
        ["семь"] = 7,
        ["восемь"] = 8,
        ["девять"] = 9
    };

    public static void Run()
    {
        Console.WriteLine();
        Console.Write("Введите цифру словом (от «ноль» до «девять»): ");
        string word = Console.ReadLine()?.Trim() ?? "";

        try
        {
            Console.WriteLine("Результат: " + ConvertWordToDigit(word));
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
    }


    public static int ConvertWordToDigit(string word)
    {
        if (string.IsNullOrWhiteSpace(word) || !Words.TryGetValue(word.Trim(), out int digit))
            throw new ArgumentException($"«{word}» — это не цифра от 0 до 9.");

        return digit;
    }
}