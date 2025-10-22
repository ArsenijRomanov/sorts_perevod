using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.Error.WriteLine("Usage: app <input.txt> <output.txt>");
            return;
        }
        
        Sorter.MergeSortedFiles(args[0], args[1]);
    }

}

static class Sorter
{
    public static void MergeSortedFiles(string inputPath, string outputPath)
    {
        using var reader = new StreamReader(inputPath);
        using var writer = new StreamWriter(outputPath);

        string? firstLine = reader.ReadLine();
        if (firstLine == null) return;
        int N = int.Parse(firstLine.Trim(), CultureInfo.InvariantCulture);
        if (N <= 0)
        {
            writer.WriteLine();
            return;
        }

        var lists = new List<long[]>(capacity: N);
        for (int i = 0; i < N; i++)
        {
            string? line = reader.ReadLine();
            if (line == null)
            {
                lists.Add(Array.Empty<long>());
                continue;
            }

            var parts = line.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            var arr = new long[parts.Length];
            for (int j = 0; j < parts.Length; j++)
                arr[j] = long.Parse(parts[j], CultureInfo.InvariantCulture);
            lists.Add(arr);
        }

        var pq = new PriorityQueue<(long v, int li, int idx), long>();

        for (int li = 0; li < lists.Count; li++)
        {
            var arr = lists[li];
            if (arr.Length > 0)
                pq.Enqueue((arr[0], li, 0), arr[0]);
        }

        bool first = true;
        while (pq.Count > 0)
        {
            var (v, li, idx) = pq.Dequeue();
            if (!first) writer.Write(' ');
            writer.Write(v.ToString(CultureInfo.InvariantCulture));
            first = false;

            int nextIdx = idx + 1;
            var arr = lists[li];
            if (nextIdx < arr.Length)
            {
                long nv = arr[nextIdx];
                pq.Enqueue((nv, li, nextIdx), nv);
            }
        }

        writer.WriteLine();
    }
}
