using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class InputValid
{
    public static int TryInt(string message)
    {
        int result = 0;
        string input = "";
        while (true)
        {
            Console.Write(message);
            input = Console.ReadLine();
            if (int.TryParse(input, out result))
            {
                return result;
            }
            Console.WriteLine("Ошибка: введите корректное число.");
        }
    }

    public static string TryPath(string message, bool mustExist)
    {
        while (true)
        {
            Console.Write(message);
            string path = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("Ошибка: Путь не может быть пустым.");
                continue;
            }

            if (mustExist && !File.Exists(path))
            {
                Console.WriteLine("Ошибка: Файл по указанному" +
                    " пути не существует.");
                continue;
            }

            try
            {
                FileInfo fi = new FileInfo(path);
                return path;
            }
            catch (Exception)
            {
                Console.WriteLine("Ошибка: Некорректный формат пути.");
            }
        }
    }

    public static decimal ReadDecimal(string message)
    {
        decimal value;
        while (true)
        {
            Console.Write(message);
            if (decimal.TryParse(Console.ReadLine(), out value))
            {
                return value;
            }
            Console.WriteLine("Ошибка: Введите корректное число ");
        }
    }
}

