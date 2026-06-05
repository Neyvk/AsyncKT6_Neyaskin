using System;
using System.Collections.Concurrent;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Исходный массив строк:");
        string[] source =
        {
            "10", "25", "11111111111111111111111", "40", "55",
            "xyz", "70", null, "90", "60"
        };
        Console.WriteLine("------------------------------------");
        Console.WriteLine(string.Join(", ", source));
        Console.WriteLine("------------------------------------");


        int[] numbers = source
            .Select(x =>
            {
                try
                {
                    return (Success: true, Value: int.Parse(x));
                }
                catch (FormatException)
                {
                    Console.WriteLine($"Неверный формат: \"{x}\"");
                    return (Success: false, Value: 0);
                }
                catch (ArgumentNullException)
                {
                    Console.WriteLine($"Пустой элемент: \"{x}\"");
                    return (Success: false, Value: 0);
                }
                catch(OverflowException)
                {
                    Console.WriteLine($"Число слишком большое: \"{x}\"");
                    return (Success: false, Value: 0);
                }
            })
            .Where(result => result.Success)
            .Select(x => x.Value)
            .ToArray();


        Console.WriteLine("------------------------------------");
        Console.WriteLine("Получившийся массив чисел:");
        Console.WriteLine("------------------------------------");
        Console.WriteLine(string.Join(", ", numbers));

        long S = numbers
            .AsParallel()
            .Select((value, index) => new
            {
                Value = value,
                LastDigit = (index + 1) % 10
            })
            .Where(item => item.LastDigit != 0 && item.Value % item.LastDigit == 0)
            .Sum(item => item.Value);

        Console.WriteLine($"Сумма S = {S}");
    }
}