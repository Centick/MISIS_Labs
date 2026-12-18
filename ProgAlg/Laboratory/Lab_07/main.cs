using System;
using System.Text;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        int[] sizes = { 5000, 20000, 40000, 50000 };

        int runs = 5;

        Console.WriteLine($"Замеры проводятся по {runs} сериям для каждого размера массива.\n");

        Console.WriteLine($"{"Размер",10} | {"Данные",16} | {"Bubble Sort (мс)",18} | {"Quick Sort (мс)",18} | {"Array.Sort (мс)",18}");
        Console.WriteLine(new string('-', 89));

        Stopwatch sw = new Stopwatch();

        var operationRows = new List<string>();
        foreach (int size in sizes)
        {
            bool sorted = size == 50000;
            string data = sorted ? "по возрастанию" : "случайные";
            long bubbleComparisons = 0;
            long bubbleSwaps = 0;
            long quickComparisons = 0;
            long quickSwaps = 0;
            double totalSimple = 0;
            double totalFast = 0;
            double totalBuiltIn = 0;

            for (int run = 0; run < runs; run++)
            {
                int[] baseArray = GenerateArray(size, -10000, 10000);
                if (sorted)
                    Array.Sort(baseArray);

                int[] arrayForBubble = (int[])baseArray.Clone();
                sw.Restart();
                BubbleSort(arrayForBubble, ref bubbleComparisons, ref bubbleSwaps);
                sw.Stop();
                totalSimple += sw.Elapsed.TotalMilliseconds;

                int[] arrayForQuick = (int[])baseArray.Clone();
                sw.Restart();
                QuickSort(arrayForQuick, 0, size - 1, ref quickComparisons, ref quickSwaps);
                sw.Stop();
                totalFast += sw.Elapsed.TotalMilliseconds;

                int[] arrayForBuiltIn = (int[])baseArray.Clone();
                sw.Restart();
                Array.Sort(arrayForBuiltIn);
                sw.Stop();
                totalBuiltIn += sw.Elapsed.TotalMilliseconds;

                if (!arrayForBubble.AsSpan().SequenceEqual(arrayForBuiltIn) ||
                    !arrayForQuick.AsSpan().SequenceEqual(arrayForBuiltIn))
                {
                    throw new InvalidOperationException("Результаты сортировки различаются.");
                }
            }

            double avgSimple = totalSimple / (double)runs;
            double avgFast = totalFast / (double)runs;
            double avgBuiltIn = totalBuiltIn / (double)runs;

            Console.WriteLine($"{size,10} | {data,16} | {avgSimple,18:F6} | {avgFast,18:F6} | {avgBuiltIn,18:F6}");
            operationRows.Add(
                $"{size,10} | {data,16} | {bubbleComparisons / (double)runs,17:F1} | " +
                $"{bubbleSwaps / (double)runs,15:F1} | {quickComparisons / (double)runs,17:F1} | " +
                $"{quickSwaps / (double)runs,15:F1}");
        }

        Console.WriteLine();
        Console.WriteLine("Среднее количество операций за прогон");
        Console.WriteLine($"{"Размер",10} | {"Данные",16} | {"Bubble сравнения",17} | {"Bubble обмены",15} | {"Quick сравнения",17} | {"Quick обмены",15}");
        Console.WriteLine(new string('-', 105));
        foreach (string row in operationRows)
            Console.WriteLine(row);
    }

    static int[] GenerateArray(int size, int min, int max)
    {
        Random rnd = new Random();
        int[] arr = new int[size];

        for (int i = 0; i < size; i++)
        {
            arr[i] = rnd.Next(min, max);
        }

        return arr;
    }

    static void BubbleSort(int[] array, ref long comparisons, ref long swaps)
    {
        for (int end = array.Length - 1; end > 0; end--)
        {
            bool swapped = false;

            for (int i = 0; i < end; i++)
            {
                comparisons++;
                if (array[i] > array[i + 1])
                {
                    (array[i], array[i + 1]) = (array[i + 1], array[i]);
                    swaps++;
                    swapped = true;
                }
            }

            if (!swapped)
                break;
        }
    }

    static void QuickSort(int[] array, int left, int right, ref long comparisons, ref long swaps)
    {
        if (left >= right)
            return;

        int pivot = array[left + (right - left) / 2];
        int i = left;
        int j = right;

        while (i <= j)
        {
            while (true)
            {
                comparisons++;
                if (array[i] >= pivot)
                    break;

                i++;
            }

            while (true)
            {
                comparisons++;
                if (array[j] <= pivot)
                    break;

                j--;
            }

            if (i <= j)
            {
                if (i < j)
                {
                    comparisons++;
                    if (array[i] != array[j])
                    {
                        (array[i], array[j]) = (array[j], array[i]);
                        swaps++;
                    }
                }

                i++;
                j--;
            }
        }

        QuickSort(array, left, j, ref comparisons, ref swaps);
        QuickSort(array, i, right, ref comparisons, ref swaps);
    }
}

