using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

[Serializable]
public struct Toy
{
    private string _name;
    private decimal _price;
    private int _minAge;
    private int _maxAge;

    public Toy(string name, decimal price, int minAge, int maxAge)
    {
        this._name = name;
        this._price = price;
        this._minAge = minAge;
        this._maxAge = maxAge;
    }

    public string Name
    {
        get
        {
            return _name;
        }
        set
        {
            _name = value;
        }
    }

    public decimal Price
    {
        get
        {
            return _price;
        }
        set
        {
            _price = value;
        }
    }

    public int MinAge
    {
        get
        {
            return _minAge;
        }
        set
        {
            _minAge = value;
        }
    }

    public int MaxAge
    {
        get
        {
            return _maxAge;
        }
        set
        {
            _maxAge = value;
        }
    }
}

internal class Task1to5
{
    

    public static class Tasks1To5
    {
        private static Random _rand;

        static Tasks1To5()
        {
            _rand = new Random();
        }

        public static void GenerateTask1File(string path, int count)
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                for (int i = 0; i < count; i++)
                {
                    writer.WriteLine(_rand.Next(-10, 11));
                }
            }
        }

        public static bool Task1(string path, int k)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Файл не найден.");
            }

            using (StreamReader reader = new StreamReader(path))
            {
                string line = "";
                int number = 0;
                while ((line = reader.ReadLine()) != null)
                {
                    if (int.TryParse(line, out number))
                    {
                        if (number == k)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public static void GenerateTask2File(string path, int lines, int maxInLine)
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                int elements = 0;
                for (int i = 0; i < lines; i++)
                {
                    elements = _rand.Next(1, maxInLine + 1);
                    for (int j = 0; j < elements; j++)
                    {
                        writer.Write(_rand.Next(-10, 11) + " ");
                    }
                    writer.WriteLine();
                }
            }
        }

        public static int Task2(string path, int k)
        {
            if (k == 0)
            {
                throw new DivideByZeroException("Деление на ноль невозможно");
            }
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Файл не найден.");
            }

            int sum = 0;
            using (StreamReader reader = new StreamReader(path))
            {
                string line = "";
                string[] parts = [];
                while ((line = reader.ReadLine()) != null)
                {
                    parts = line.Split(new char[] { ' ', '\t' },
                        StringSplitOptions.RemoveEmptyEntries);
                    foreach (string s in parts)
                    {
                        int n;
                        if (int.TryParse(s, out n))
                        {
                            if (n % k == 0)
                            {
                                sum += n;
                            }
                        }
                    }
                }
            }
            return sum;
        }

        public static void Task3(string inPath, string outPath)
        {
            if (!File.Exists(inPath))
            {
                throw new FileNotFoundException("Исходный файл не найден.");
            }

            using (StreamReader reader = new StreamReader(inPath))
            using (StreamWriter writer = new StreamWriter(outPath))
            {
                string line = "";
                while ((line = reader.ReadLine()) != null)
                {
                    bool hasDigit = false;
                    foreach (char c in line)
                    {
                        if (char.IsDigit(c))
                        {
                            hasDigit = true;
                            break;
                        }
                    }
                    if (!hasDigit) writer.WriteLine(line);
                }
            }
        }


        public static void GenerateTask4File(string path, int count)
        {
            using (BinaryWriter bw = new BinaryWriter(File.Open(path, FileMode.Create)))
            {
                for (int i = 0; i < count; i++)
                {
                    bw.Write(_rand.Next(1, 10));
                }
            }
        }

        public static void Task4(string inPath, string outPath)
        {
            if (!File.Exists(inPath)) throw new FileNotFoundException("Исходный файл не найден.");

            HashSet<int> seen = new HashSet<int>();
            using (BinaryReader br = new BinaryReader(File.Open(inPath, FileMode.Open)))
            using (BinaryWriter bw = new BinaryWriter(File.Open(outPath, FileMode.Create)))
            {
                while (br.BaseStream.Position != br.BaseStream.Length)
                {
                    int val = br.ReadInt32();
                    if (!seen.Contains(val))
                    {
                        seen.Add(val);
                        bw.Write(val);
                    }
                }
            }
        }

        public static void GenerateTask5File(string path, int count)
        {
            Toy[] toys = new Toy[count];
            for (int i = 0; i < count; i++)
            {
                toys[i] = new Toy("Игрушка_" + i, (decimal)_rand.Next(100, 1500),
                    _rand.Next(1, 6), _rand.Next(5, 12));
            }

            XmlSerializer xs = new XmlSerializer(typeof(Toy[]));
            using (FileStream fs = new FileStream(path, FileMode.Create))
            {
                xs.Serialize(fs, toys);
            }
        }

        public static List<string> Task5(string path, decimal k)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Файл не найден.");
            }

            List<string> result = new List<string>();
            XmlSerializer xs = new XmlSerializer(typeof(Toy[]));

            using (FileStream fs = new FileStream(path, FileMode.Open))
            {
                Toy[] toys = (Toy[])xs.Deserialize(fs);
                foreach (Toy t in toys)
                {
                    if (t.Price <= k && t.MinAge <= 5 && t.MaxAge >= 5)
                    {
                        result.Add(t.Name);
                    }
                }
            }
            return result;
        }
    }
}
