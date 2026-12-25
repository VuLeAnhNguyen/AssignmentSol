class Program
{
    static double[] InputScores(int n)
    {
        double[] arr = new double[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nhập điểm sinh viên thứ {i + 1}: ");

            double num;
            while (!(double.TryParse(Console.ReadLine(), out num) && num >= 0 && num <= 10))
            {
                Console.WriteLine("Điểm sinh viên phải là số thực, thuộc khoảng 0-10");
                Console.Write($"Thử lại - Nhập điểm sinh viên thứ {i + 1}: ");
            }
            arr[i] = num;
        }
        return arr;
    }

    static string ClassifyScore(double score) => score switch
    {
        >= 8 => "Giỏi",
        >= 6.5 => "Khá",
        >= 5 => "Trung bình",
        >= 0 => "Yếu",
        _ => "Error_Unknown"
    };

    static void PrintScores(double[] scores)
    {
        Console.WriteLine($"{"STT",-8}{"Điểm",-6}Xếp loại");
        for (int i = 0; i < scores.Length; i++)
        {
            Console.WriteLine($"{(i + 1),-8}{scores[i],-6}{ClassifyScore(scores[i])}");
        }
    }

    //-------------------

    static double CalculatedAverage(double[] scores)
    {
        double sum = 0;
        for (int i = 0; i < scores.Length; i++)
        {
            sum += scores[i];
        }
        double average = sum / (double)scores.Length;
        return average;
    }

    static int FindTopStudent(double[] scores)
    {
        if (scores.Length <= 0)
        {
            return -1;
        }

        int stt = 0;
        double current = scores[0];

        for (int i = 1; i < scores.Length; i++)
        {
            if (current < scores[i])
            {
                current = scores[i];
                stt = i + 1;
            }
        }
        return stt;

    }

    static int CountPassed(double[] scores)
    {
        int count = 0;
        foreach (var score in scores)
        {
            if (score >= 5)
            {
                count++;
            }
        }
        return count;
    }

    static double CaculatedPassRate(double[] scores)
    {
        if (scores.Length <= 0)
        {
            return 0;
        }
        return ((double)CountPassed(scores) / scores.Length) * 100;

    }

    //-------------
    static void SaveScoresToFile(double[] scores, string path)
    {
        using StreamWriter writer = new(path);
        for (int i = 0; i < scores.Length; i++)
        {
            writer.WriteLine($"{i}:{scores[i]}");
        }
    }

    static double[] LoadScoresFromFile(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("Không tìm thấy tệp");
            return Array.Empty<double>();
        }
        string[] lines = File.ReadAllLines(path);
        double[] results = new double[lines.Length];

        for (int i = 0; i < results.Length; i++)
        {
            string[] temp = lines[i].Split(':');
            results[i] = double.Parse(temp[1]);
        }
        return results;
    }

    //--
    static void RunPart1()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        double[] scores = InputScores(5);

        SaveScoresToFile(scores, "score.txt");
        double[] test = LoadScoresFromFile("score.txt");

        Console.WriteLine();
        PrintScores(test);
        Console.WriteLine();

        Console.WriteLine("Trung bình= " + CalculatedAverage(scores));
        Console.WriteLine("Cao nhất: STT" + FindTopStudent(scores));
        Console.WriteLine("Số đạt = " + CountPassed(scores));
        Console.WriteLine("Tỉ lệ đạt = " + CaculatedPassRate(scores));
    }

    //------end b1
    //
    //

    static double[] CalculatedFinalScores(double[,] m, double[] weights)
    {
        int row = m.GetLength(0);
        int col = m.GetLength(1);

        double[] results = new double[row];

        for (int i = 0; i < row; i++)
        {
            double finalScore = 0;
            for (int j = 0; j < col; j++)
            {
                finalScore += weights[j] * m[i, j];
            }
            results[i] = finalScore;
        }
        return results;
    }

    static double[] AverageByComponent(double[,] m)
    {
        int row = m.GetLength(0);
        int col = m.GetLength(1);

        double[] results = new double[col];

        for (int j = 0; j < col; j++)
        {
            for (int i = 0; i < row; i++)
            {
                results[j] += m[i, j];
            }
            results[j] /= (double)row;
        }

        return results;
    }

    static void FindLowestScore(double[,] m, out int student, out int component)
    {
        int row = m.GetLength(0);
        int col = m.GetLength(1);

        double[] results = new double[row];
        double current = m[0, 0];
        int r = 1;
        int c = 1;

        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < col; j++)
            {
                if (current > m[i, j])
                {
                    current = m[i, j];
                    r = i + 1;
                    c = j + 1;
                }
            }
        }
        student = r;
        component = c;
    }

    static void PrintMatrix(double[,] m, double[] weights)
    {
        int row = m.GetLength(0);
        int col = m.GetLength(1);

        double[] finals = CalculatedFinalScores(m, weights);

        Console.WriteLine($"{"Sinh viên",-10} {"Chuyên cần",-10} {"Giữa kì",-10} {"Cuối kì",-10} {"Tổng kết"}");

        for (int i = 0; i < row; i++)
        {
            string stt = "STT" + (i + 1).ToString();
            Console.Write($"{stt,-10} ");
            for (int j = 0; j < col; j++)
            {
                Console.Write($"{m[i, j],-10} ");
            }
            Console.WriteLine($"{finals[i],-10} ");
        }
    }

    static void SelectionSort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 0; i + 1 < n; i++)
        {
            int m = i;
            for (int j = i + 1; j < n; j++)
            {
                if (arr[j] < arr[m])
                {
                    m = j;
                }
            }
            if (m != i)
            {
                int temp = arr[i];
                arr[i] = arr[m];
                arr[m] = temp;
            }
        }
    }
    static int[] GetTopStudent(double[] finals, int k)
    {
        int n = finals.Length;
        double[] sorted = (double[])finals.Clone();
        int[] stt = new int[n];

        for (int i = 0; i < n; i++)
        {
            stt[i] = i + 1;
        }

        for (int i = 0; i + 1 < n; i++)
        {
            int m = i;
            for (int j = i + 1; j < n; j++)
            {
                if (sorted[j] > sorted[m])
                {
                    m = j;
                }
            }
            if (m != i)
            {
                double temp = sorted[i];
                sorted[i] = sorted[m];
                sorted[m] = temp;

                int _temp = stt[i];
                stt[i] = stt[m];
                stt[m] = _temp;
            }
        }
        if (k > n) k = n;

        int[] result = new int[k];

        for (int i = 0; i < k; i++)
        {
            result[i] = stt[i];
        }
        return result;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        double[,] grades =
        {
            { 5d,5d,5d },
            { 5d,5d,5d },
            { 9d,9d,9d },
            { 10d,10d,10d },
            { 10d,10d,10d }
        };
        double[] weights = { 0.1, 0.3, 0.6 };

        PrintMatrix(grades, weights);

        int[] test = GetTopStudent(CalculatedFinalScores(grades, weights), 3);
        foreach (var item in test)
        {
            Console.WriteLine(item);
        }
    }


}
