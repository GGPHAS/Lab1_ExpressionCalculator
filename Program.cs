using System.Globalization;
using System.Text;

namespace Lab1_ExpressionCalculator;

internal class Program
{
    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        List<string> history = new();
        bool isRunning = true;

        Console.WriteLine("=== Консольний калькулятор виразів ===");

        while (isRunning)
        {
            Console.WriteLine();
            Console.WriteLine("=== Меню ===");
            Console.WriteLine("1. Обчислити вираз");
            Console.WriteLine("2. Показати історію обчислень");
            Console.WriteLine("0. Вихід");

            int choice = ReadInt("Ваш вибір: ", 0, 2);

            isRunning = choice switch
            {
                1 => HandleCalculate(history),
                2 => HandleShowHistory(history),
                0 => false,
                _ => true
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    static bool HandleCalculate(List<string> history)
    {
        Console.Write("Введіть вираз (наприклад, 12 + 7 або 12.5*2): ");
        string? input = Console.ReadLine();

        if (!TryParseExpression(input, out double left, out char op, out double right, out string parseError))
        {
            Console.WriteLine($"Помилка: {parseError}");
            return true;
        }

        if (!TryCalculate(left, op, right, out double result, out string calcError))
        {
            Console.WriteLine($"Помилка: {calcError}");
            return true;
        }

        string entry = $"{FormatNumber(left)} {op} {FormatNumber(right)} = {FormatNumber(result)}";
        history.Add(entry);

        Console.WriteLine($"Результат: {entry}");
        return true;
    }

    static bool HandleShowHistory(List<string> history)
    {
        Console.WriteLine();
        Console.WriteLine("--- Історія обчислень ---");

        if (history.Count == 0)
        {
            Console.WriteLine("Історія порожня. Спочатку виконайте хоча б одне обчислення.");
            return true;
        }

        for (int i = 0; i < history.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {history[i]}");
        }

        return true;
    }

    static bool TryParseExpression(string? input, out double left, out char op, out double right, out string error)
    {
        left = 0;
        right = 0;
        op = '\0';
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(input))
        {
            error = "Введено порожній рядок. Використовуйте формат: число оператор число.";
            return false;
        }

        string trimmed = input.Trim();
        string[] parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string leftText;
        string rightText;

        if (parts.Length == 3)
        {
            if (parts[1].Length != 1)
            {
                error = $"Некоректний оператор \"{parts[1]}\". Очікується один символ (+, -, *, /).";
                return false;
            }

            leftText = parts[0];
            op = parts[1][0];
            rightText = parts[2];
        }
        else if (parts.Length == 1)
        {
            int opIndex = FindOperatorIndex(parts[0]);

            if (opIndex <= 0 || opIndex >= parts[0].Length - 1)
            {
                error = "Не вдалося розпізнати вираз. Використовуйте формат: число оператор число.";
                return false;
            }

            leftText = parts[0][..opIndex];
            op = parts[0][opIndex];
            rightText = parts[0][(opIndex + 1)..];
        }
        else
        {
            error = "Некоректний формат виразу. Введіть у вигляді: 12 + 7 або 12+7.";
            return false;
        }

        if (!TryParseDouble(leftText, out left))
        {
            error = $"Не вдалося розпізнати перше число: \"{leftText}\".";
            return false;
        }

        if (!TryParseDouble(rightText, out right))
        {
            error = $"Не вдалося розпізнати друге число: \"{rightText}\".";
            return false;
        }

        return true;
    }

    static int FindOperatorIndex(string compact)
    {
        for (int i = 1; i < compact.Length; i++)
        {
            char c = compact[i];

            if (!char.IsDigit(c) && c != '.' && c != ',')
            {
                return i;
            }
        }

        return -1;
    }

    static bool TryParseDouble(string text, out double value)
    {
        string normalized = text.Replace(',', '.');
        bool parsed = double.TryParse(
            normalized,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out value);

        return parsed && double.IsFinite(value);
    }

    static bool TryCalculate(double left, char op, double right, out double result, out string error)
    {
        result = 0;
        error = string.Empty;

        switch (op)
        {
            case '+':
                result = left + right;
                return true;
            case '-':
                result = left - right;
                return true;
            case '*':
                result = left * right;
                return true;
            case '/':
                if (right == 0)
                {
                    error = "Ділення на нуль неможливе.";
                    return false;
                }

                result = left / right;
                return true;
            default:
                error = $"Непідтримувана операція \"{op}\". Дозволені оператори: +, -, *, /.";
                return false;
        }
    }

    static string FormatNumber(double value)
    {
        double normalized = value == 0 ? 0 : value;
        return normalized.ToString("G", CultureInfo.InvariantCulture);
    }

    static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Некоректне значення. Введіть ціле число від {min} до {max}.");
        }
    }
}
