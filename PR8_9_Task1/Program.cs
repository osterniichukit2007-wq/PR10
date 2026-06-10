using System;

public class NotPositiveNumberException : Exception
{
    public NotPositiveNumberException(string message) : base(message)
    {
    }
}

public class NotFractionalNumberException : Exception
{
    public NotFractionalNumberException(string message) : base(message)
    {
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Write("Введіть додатне дробове число: ");
        string input = Console.ReadLine() ?? string.Empty;

        try
        {
            double number = double.Parse(input);

            if (number <= 0)
            {
                throw new NotPositiveNumberException("Помилка: число повинно бути додатним.");
            }

            if (number % 1 == 0)
            {
                throw new NotFractionalNumberException("Помилка: число повинно бути дробовим.");
            }

            Console.WriteLine($"Введене число коректне: {number}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Помилка: введене значення не є числом.");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Помилка: введене число виходить за межі допустимого діапазону.");
        }
        catch (NotPositiveNumberException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (NotFractionalNumberException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Невідома помилка: " + ex.Message);
        }
    }
}
