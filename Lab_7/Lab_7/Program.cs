using static Task1to5;

internal class Program
{
    private static void Main(string[] args)
    {
        try
        {
            
            string path1 = "task1.txt";
            Tasks1To5.GenerateTask1File(path1, 20);
            Console.WriteLine($"Файл {path1} сгенерирован.");
            int k1 = InputValid.TryInt("Введите число k для поиска в файле: ");
            bool found1 = Tasks1To5.Task1(path1, k1);
            Console.WriteLine($"Результат: Число {k1} {(found1 ? "НАЙДЕНО" : "НЕ НАЙДЕНО")} в файле.\n");

            
            string path2 = "task2.txt";
            Tasks1To5.GenerateTask2File(path2, 5, 5);
            Console.WriteLine($"Файл {path2} сгенерирован.");
            int k2;
            while (true)
            {
                k2 = InputValid.TryInt("Введите число k для проверки кратности (не 0): ");
                if (k2 != 0) break;
                Console.WriteLine("Ошибка: На ноль делить нельзя!");
            }
            int sum2 = Tasks1To5.Task2(path2, k2);
            Console.WriteLine($"Результат: Сумма элементов, кратных {k2}, равна {sum2}.\n");

            
            string path3In = "task3_in.txt";
            string path3Out = "task3_out.txt";
            using (StreamWriter sw = new StreamWriter(path3In))
            {
                sw.WriteLine("Эта строка состоит только из букв.");
                sw.WriteLine("А в этой строке есть цифра 5.");
                sw.WriteLine("Здесь снова только текст без чисел.");
            }
            Tasks1To5.Task3(path3In, path3Out);
            Console.WriteLine($"Файл {path3In} обработан. Строки без цифр сохранены в {path3Out}.\n");

            
            string path4In = "task4_in.bin";
            string path4Out = "task4_out.bin";
            Tasks1To5.GenerateTask4File(path4In, 15);
            Tasks1To5.Task4(path4In, path4Out);
            Console.WriteLine($"Бинарный файл {path4In} обработан. Уникальные значения записаны в {path4Out}.\n");

            
            string path5 = "task5_toys.xml";
            Tasks1To5.GenerateTask5File(path5, 10);
            Console.WriteLine($"XML файл {path5} сгенерирован.");
            decimal maxPrice = InputValid.ReadDecimal("Введите максимальную цену k (например, 1000): ");
            List<string> toys = Tasks1To5.Task5(path5, maxPrice);
            Console.WriteLine("Подходящие игрушки:");
            if (toys.Count == 0) Console.WriteLine(" (Таких игрушек не найдено)");
            else foreach (string t in toys) Console.WriteLine(" - " + t);
            Console.WriteLine("\n");

            
            List<int> list6 = new List<int> { 5, 2, 8, 2, 1, 2, 9 };
            Console.WriteLine("Исходный список: 5, 2, 8, 2, 1, 2, 9");
            int valToRemove = InputValid.TryInt("Введите число для удаления из списка: ");
            Task6to10.Task6(list6, valToRemove);
            Console.Write("Результат: ");
            foreach (int i in list6) Console.Write(i + " ");
            Console.WriteLine("\n");

            
            LinkedList<int> list7 = new LinkedList<int>();
            int[] arr7 = { 1, 9, 2, 3, 4, 9, 5 };
            foreach (int i in arr7) list7.AddLast(i);
            Console.WriteLine("Исходный список: 1, 9, 2, 3, 4, 9, 5");
            int eToReverse = InputValid.TryInt("Введите число E: ");
            Task6to10.Task7(list7, eToReverse);
            Console.Write("Результат: ");
            LinkedListNode<int> node = list7.First;
            while (node != null)
            {
                Console.Write(node.Value + " "); node = node.Next;
            }
            Console.WriteLine("\n");

            
            HashSet<string> allMovies = new HashSet<string> { "Дюна", "Матрица", "Аватар", "Начало" };
            Dictionary<string, HashSet<string>> views = new Dictionary<string, HashSet<string>>
                {
                    { "Студент1", new HashSet<string> { "Дюна", "Матрица" } },
                    { "Студент2", new HashSet<string> { "Дюна", "Начало", "Матрица" } },
                    { "Студент3", new HashSet<string> { "Дюна" } }
                };
            Console.WriteLine("Сгенерированы данные: 3 зрителя, 4 фильма.");
            Task6to10.Task8(allMovies, views);
            Console.WriteLine("\n");

           
            string path9 = "task9_text.txt";
            using (StreamWriter sw = new StreamWriter(path9))
            {
                sw.WriteLine("Жаба бежала по лужам. Бабушка купила бублик.");
            }
            Console.WriteLine($"Файл {path9} создан.");
            Task6to10.Task9(path9);
            Console.WriteLine("\n");

            
            string path10 = "task10_phones.txt";
            using (StreamWriter sw = new StreamWriter(path10))
            {
                sw.WriteLine("4");
                sw.WriteLine("Иванов И.И. 555-11-22");
                sw.WriteLine("Петров П.П. 555-11-22");
                sw.WriteLine("Сидоров С.С. 555-33-44");
                sw.WriteLine("Смирнов А.А. 555-35-35");
            }
            Console.WriteLine($"Файл {path10} создан.");
            double avgEmployees = Task6to10.Task10(path10);
            Console.WriteLine($"Среднее количество сотрудников в подразделении: {avgEmployees:F2}\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nОшибка: {ex.Message}");
        }
        Console.ReadLine();
    }
}