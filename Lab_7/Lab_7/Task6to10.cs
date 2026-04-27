using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class Task6to10
{
    public static void Task6(List<int> list, int val)
    {
        if (list == null)
        {
            throw new ArgumentNullException("Список не может быть null.");
        }

        for (int i = list.Count - 1; i >= 0; i--)
        {
            if (list[i] == val) list.RemoveAt(i);
        }
    }

    public static void Task7(LinkedList<int> list, int e)
    {
        if (list == null)
        {
            throw new ArgumentNullException("Список не может быть null.");
        }

        LinkedListNode<int> first = list.First;
        while (first != null && first.Value != e)
        {
            first = first.Next;
        }

        LinkedListNode<int> last = list.Last;
        while (last != null && last.Value != e)
        {
            last = last.Previous;
        }

        if (first == null || last == null || first == last)
        {
            return;
        }

        List<int> midValues = new List<int>();
        LinkedListNode<int> curr = first.Next;

        while (curr != null && curr != last)
        {
            midValues.Add(curr.Value);
            curr = curr.Next;
        }

        curr = first.Next;
        for (int i = midValues.Count - 1; i >= 0; i--)
        {
            curr.Value = midValues[i];
            curr = curr.Next;
        }
    }

    public static void Task8(HashSet<string> allMovies, Dictionary<string, HashSet<string>> spectatorsViews)
    {
        HashSet<string> watchedAll = new HashSet<string>(allMovies);

        HashSet<string> watchedAny = new HashSet<string>();
        foreach (KeyValuePair<string, HashSet<string>> spectator in spectatorsViews)
        {
            watchedAll.IntersectWith(spectator.Value);
            watchedAny.UnionWith(spectator.Value);
        }

        HashSet<string> watchedSome = new HashSet<string>(watchedAny);
        watchedSome.ExceptWith(watchedAll);
       
        HashSet<string> watchedNone = new HashSet<string>(allMovies);
        watchedNone.ExceptWith(watchedAny);

        Console.WriteLine("Посмотрели все: " + string.Join(", ", watchedAll));
        Console.WriteLine("Посмотрели некоторые: " + string.Join(", ", watchedSome));
        Console.WriteLine("Никто не смотрел: " + string.Join(", ", watchedNone));
    }

    public static void Task9(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Файл не найден.");
        }
        char[] Char = new char[]
        { 'б', 'в', 'г', 'д', 'ж', 'з', 'й', 'л', 'м', 'н', 'р' };
        Dictionary<char, int> counts = new Dictionary<char, int>();
        foreach (char c in Char)
        {
            counts.Add(c, 0);
        }

        string text = File.ReadAllText(path).ToLower() + " ";
        string word = "";

        foreach (char c in text)
        {
            if (char.IsLetter(c))
            {
                word += c;
            }
            else if (word.Length > 0)
            {
                HashSet<char> unique = new HashSet<char>();
                foreach (char wc in word)
                {
                    if (counts.ContainsKey(wc))
                    {
                        unique.Add(wc);
                    }
                }
                foreach (char uc in unique)
                {
                    counts[uc]++;
                }
                word = "";
            }
        }

        Console.Write("Звонкие согласные, входящие более чем в одно слово: ");
        bool found = false;
        foreach (KeyValuePair<char, int> kvp in counts)
        {
            if (kvp.Value > 1)
            {
                Console.Write(kvp.Key + " ");
                found = true;
            }
        }
        if (!found)
        {
            Console.Write("(нет таких)");
        }
        Console.WriteLine();
    }

    public static double Task10(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Файл не найден.");
        }

        Dictionary<string, int> deps = new Dictionary<string, int>();
        int n = 0;

        using (StreamReader sr = new StreamReader(path))
        {
            string firstLine = sr.ReadLine();
            if (firstLine == null || !int.TryParse(firstLine.Trim(), out n))
            {
                throw new FormatException("Файл имеет неверный формат");
            }

            for (int i = 0; i < n; i++)
            {
                string line = sr.ReadLine();
                if (line == null)
                {
                    break;
                }

                string[] parts = line.Split(new char[] { ' ', '\t' },
                    StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 3)
                {
                    string phone = parts[parts.Length - 1];
                    if (!deps.ContainsKey(phone))
                    {
                        deps.Add(phone, 0);
                    }
                    deps[phone]++;
                }
            }
        }

        if (deps.Count == 0)
        {
            return 0;
        }
        return (double)n / deps.Count;
    }
}


