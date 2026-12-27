using System.Reflection.Metadata.Ecma335;

class Program
{
//1.1
    static double[] InputScores(int n)
    {
        double[] scores = new double[n];

        for (int i = 0; i < n; i++)
        {
            double num;
            Console.Write($"Nhap so diem thu {i + 1}: ");
            while (!(double.TryParse(Console.ReadLine(), out num) && num >= 0 && num <= 10))
            {
                Console.Write("Nhap lai: ");
            }
            scores[i] = num;
        }
        return scores;
    }
    static string ClassifyScores(double score)
    {
        string result = score switch
        {
            >= 8.5 => "Giỏi",
            >= 6.5 => "Khá",
            >= 5 => "Trung bình",
            _ => "Yếu"
        };
        return result;
    }

    static void PrintScores(double[] scores)
    {
        int n = scores.Length;
        Console.WriteLine("STT\tĐiểm\tXếp loại");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"{i + 1}\t{scores[i]:N2}\t{ClassifyScores(scores[i])}");
            Console.WriteLine();
        }
    }
//1.2
    static double CalculateAverage(double[] scores)
    {
        double sum = 0;
        foreach (double score in scores)
        {
            sum += score;
        }

        return sum / (double)scores.Length;
    }

    static int FindTopStudent(double[] scores)
    {
        int n = scores.Length;
        if (n < 1)
        {
            return -1;
        }

        int key = 0;
        for (int i = 1; i < n; i++)
        {
            if (scores[key] < scores[i])
            {
                key = i;
            }
        }
        return key + 1;
    }

    static int CountPassed(double[] scores)
    {
        int n = scores.Length;
        int passedCount = 0;

        for (int i = 0; i < n; i++)
        {
            if (scores[i] >= 5.0)
            {
                passedCount++;
            }
        }
        return passedCount;
    }

    static double CalculatePassRate(double[] scores)
    {
        int n = scores.Length;
        if (n < 1)
        {
            return 0;
        }

        return (CountPassed(scores) / (double)n) * 100;
    }
//1.3
    static void SaveScoresToFile(double[] scores, string path)
    {
        int n = scores.Length;
        using (var writer = new StreamWriter(path))
        {
            for (int i = 0; i < n; i++)
            {
                writer.WriteLine($"{i + 1}:{scores[i]:N2}");
            }
        }
    }

    static double[] LoadScoresFromFile(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException();
            }
            string[] lines = File.ReadAllLines(path);
            int n = lines.Length;
            double[] scores = new double[n];

            for (int i = 0; i < n; i++)
            {
                string[] temp = lines[i].Split(':');
                scores[i] = double.Parse(temp[1]);
            }
            return scores;
        }
        catch (FileNotFoundException e1)
        {
            Console.WriteLine("Không tìm thấy tệp");
            return Array.Empty<double>();
        }
    }
    static void RunPart1()
    {
        double[] scores = InputScores(10);
        SaveScoresToFile(scores, "scores.txt");

        double[] newArr = LoadScoresFromFile("scores.txt");

        PrintScores(newArr);
        Console.WriteLine("-----------");
        Console.WriteLine("Avr: " + CalculateAverage(newArr));
        Console.WriteLine("Top: " + FindTopStudent(newArr));
        Console.WriteLine("Passed: " + CountPassed(newArr));
        Console.WriteLine("PassRate: " + CalculatePassRate(newArr));
    }
// PART 22222222222222222222222222222222222222222222222222222222222














    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        RunPart1();
    }


}