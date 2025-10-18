using System.Diagnostics;

class FileCopyExample
{
    static void Main()
    {
        string sourceFile = @"C:\_primary\text1.txt";

        string sequentialCopy = @"C:\_secondary";

        string parallelCopy = @"C:\_secondary1";

        int fileCount = 100;

        Console.WriteLine("=== ПОСЛЕДОВАТЕЛЬНОЕ КОПИРОВАНИЕ ===");
        long seqTime = MeasureTime(() => {
            for (int i = 1; i <= fileCount; i++)
            {
                string destFile = Path.Combine(sequentialCopy, $"sequential_file_{i:000}.txt");
                File.Copy(sourceFile, destFile, true);

                if (i % 20 == 0) 
                Console.WriteLine($"  Создано {i}/{fileCount} файлов...");
            }
        });

        Console.WriteLine("\n=== ПАРАЛЛЕЛЬНОЕ КОПИРОВАНИЕ ===");
        long parTime = MeasureTime(() => {
            int completed = 0;
            object lockObject = new object();

            Parallel.For(1, fileCount + 1, i => {
                string destFile = Path.Combine(parallelCopy, $"parallel_file_{i:000}.txt");
                File.Copy(sourceFile, destFile, true);

                int current;
                lock (lockObject)
                {
                    completed++;
                    current = completed;
                }

                if (current % 20 == 0)
                Console.WriteLine($"  Создано {current}/{fileCount} файлов...");
            });
        });

        Console.WriteLine($"\nРезультаты:");
        Console.WriteLine($"Последовательно: {seqTime} мс");
        Console.WriteLine($"Параллельно: {parTime} мс");

        Console.Write("\nЧтобы удалить файлы из папок, введите 0. Если нет, введите любую цифру: ");

        int choise = Convert.ToInt32(Console.ReadLine());
        if (choise == 0)
        {
            string[] allFiles = Directory.GetFiles(@"C:\_secondary");
            foreach (string file in allFiles)
            {
                File.Delete(file);
            }

            string[] allFiles1 = Directory.GetFiles(@"C:\_secondary1");
            foreach (string file in allFiles1)
            {
                File.Delete(file);
            }
        }
        else { }
    }

    static long MeasureTime(Action action)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        try
        {
            action();
            stopwatch.Stop();
            return stopwatch.ElapsedMilliseconds;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при копировании: {ex.Message}");
            stopwatch.Stop();
            return -1;
        }
    }
}