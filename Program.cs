using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Task1();
        Task2();
        Task3();
        Task4();
        Task5();
        Task6();
    }

    // Задача 1. Greedy: выбираем заявку с самым ранним временем окончания.
    // Это позволяет оставить максимум времени для следующих заявок.
    static void Task1()
    {
        int[,] intervals =
        {
            { 1, 2 },
            { 2, 3 },
            { 3, 4 },
            { 1, 3 }
        };

        int n = intervals.GetLength(0);
        var jobs = new (int Start, int End)[n];

        for (int i = 0; i < n; i++)
            jobs[i] = (intervals[i, 0], intervals[i, 1]);

        Array.Sort(jobs, (a, b) => a.End.CompareTo(b.End));

        int count = 0;
        int lastEnd = -1;

        foreach (var job in jobs)
        {
            if (job.Start >= lastEnd)
            {
                count++;
                lastEnd = job.End;
            }
        }

        Console.WriteLine("Задача 1: " + count);
    }

    // Задача 2. Stack with minimum and maximum.
    // Храним минимум и максимум для каждого состояния стека,
    // поэтому PUSH, POP, MIN и MAX работают за O(1).
    static void Task2()
    {
        var stack = new Stack<(int Value, int Min, int Max)>();

        string[] commands =
        {
            "PUSH 3",
            "PUSH -2",
            "MIN",
            "PUSH 5",
            "MAX",
            "POP",
            "MIN"
        };

        Console.WriteLine("Задача 2:");

        foreach (string command in commands)
        {
            string[] parts = command.Split(' ');

            if (parts[0] == "PUSH")
            {
                int value = int.Parse(parts[1]);

                int min = stack.Count == 0
                    ? value
                    : Math.Min(value, stack.Peek().Min);

                int max = stack.Count == 0
                    ? value
                    : Math.Max(value, stack.Peek().Max);

                stack.Push((value, min, max));
            }
            else if (parts[0] == "POP")
            {
                stack.Pop();
            }
            else if (parts[0] == "MIN")
            {
                Console.WriteLine(stack.Peek().Min);
            }
            else if (parts[0] == "MAX")
            {
                Console.WriteLine(stack.Peek().Max);
            }
        }
    }

    // Задача 3. Quickselect.
    // Находим элемент с индексом k - 1 без полной сортировки массива.
    // Среднее время O(n), дополнительная память O(1).
    static void Task3()
    {
        int[] numbers = { 7, 10, 4, 3, 20, 15 };
        int k = 3;

        int left = 0;
        int right = numbers.Length - 1;
        int target = k - 1;

        while (left <= right)
        {
            int pivot = numbers[Random.Shared.Next(left, right + 1)];

            int less = left;
            int current = left;
            int greater = right;

            while (current <= greater)
            {
                if (numbers[current] < pivot)
                {
                    (numbers[less], numbers[current]) =
                        (numbers[current], numbers[less]);

                    less++;
                    current++;
                }
                else if (numbers[current] > pivot)
                {
                    (numbers[current], numbers[greater]) =
                        (numbers[greater], numbers[current]);

                    greater--;
                }
                else
                {
                    current++;
                }
            }

            if (target < less)
                right = less - 1;
            else if (target > greater)
                left = greater + 1;
            else
                break;
        }

        Console.WriteLine("Задача 3: " + numbers[target]);
    }

    // Задача 4. Greedy + DSU.
    // Сначала рассматриваем заказы с наибольшей прибылью.
    // DSU находит последний свободный слот до крайнего срока.
    static void Task4()
    {
        (int Deadline, int Profit)[] jobs =
        {
            (2, 100),
            (1, 19),
            (2, 27),
            (1, 25),
            (3, 15)
        };

        Array.Sort(jobs, (a, b) => b.Profit.CompareTo(a.Profit));

        int n = jobs.Length;
        int[] parent = new int[n + 1];

        for (int i = 0; i <= n; i++)
            parent[i] = i;

        long totalProfit = 0;

        foreach (var job in jobs)
        {
            int deadline = Math.Min(job.Deadline, n);
            int slot = Find(parent, deadline);

            if (slot > 0)
            {
                totalProfit += job.Profit;
                parent[slot] = Find(parent, slot - 1);
            }
        }

        Console.WriteLine("Задача 4: " + totalProfit);
    }

    static int Find(int[] parent, int x)
    {
        if (parent[x] != x)
            parent[x] = Find(parent, parent[x]);

        return parent[x];
    }

    // Задача 5. LFU Cache.
    // Dictionary обеспечивает быстрый поиск ключа.
    // Для каждой частоты хранится двусвязный список:
    // при равной частоте удаляется самый давно использованный ключ.
    static void Task5()
    {
        var cache = new LFUCache(2);

        Console.WriteLine("Задача 5:");

        cache.Put(1, 10);
        cache.Put(2, 20);

        Console.WriteLine(cache.Get(1));

        cache.Put(3, 30);

        Console.WriteLine(cache.Get(2));
        Console.WriteLine(cache.Get(3));

        cache.Put(1, 11);

        Console.WriteLine(cache.Get(1));
    }

    class CacheNode
    {
        public int Key;
        public int Value;
        public int Frequency = 1;

        public CacheNode(int key, int value)
        {
            Key = key;
            Value = value;
        }
    }

    class LFUCache
    {
        private readonly int capacity;
        private int minFrequency = 0;

        private readonly Dictionary<int, CacheNode> nodes = new();
        private readonly Dictionary<int, LinkedList<CacheNode>> lists = new();

        public LFUCache(int capacity)
        {
            this.capacity = capacity;
        }

        public int Get(int key)
        {
            if (!nodes.ContainsKey(key))
                return -1;

            CacheNode node = nodes[key];
            IncreaseFrequency(node);

            return node.Value;
        }

        public void Put(int key, int value)
        {
            if (nodes.ContainsKey(key))
            {
                CacheNode existing = nodes[key];
                existing.Value = value;
                IncreaseFrequency(existing);
                return;
            }

            if (nodes.Count == capacity)
            {
                LinkedList<CacheNode> minList = lists[minFrequency];
                CacheNode removed = minList.Last!.Value;

                minList.RemoveLast();
                nodes.Remove(removed.Key);
            }

            CacheNode node = new CacheNode(key, value);
            nodes[key] = node;

            if (!lists.ContainsKey(1))
                lists[1] = new LinkedList<CacheNode>();

            lists[1].AddFirst(node);
            minFrequency = 1;
        }

        private void IncreaseFrequency(CacheNode node)
        {
            int oldFrequency = node.Frequency;
            LinkedList<CacheNode> oldList = lists[oldFrequency];

            oldList.Remove(node);

            if (oldList.Count == 0 && minFrequency == oldFrequency)
                minFrequency++;

            node.Frequency++;

            if (!lists.ContainsKey(node.Frequency))
                lists[node.Frequency] = new LinkedList<CacheNode>();

            lists[node.Frequency].AddFirst(node);
        }
    }

    // Задача 6. Quickselect + Sorting.
    // Отбираем первые k точек с помощью Quickselect,
    // затем сортируем только выбранные точки.
    // Среднее время O(n + k log k).
    static void Task6()
    {
        (long X, long Y, int Index, long Distance)[] points =
        {
            (1, 2, 1, 5),
            (-1, 1, 2, 2),
            (0, 0, 3, 0),
            (1, 1, 4, 2),
            (-2, 0, 5, 4)
        };

        int k = 3;

        int left = 0;
        int right = points.Length - 1;

        while (left <= right)
        {
            var pivot = points[Random.Shared.Next(left, right + 1)];

            int less = left;
            int current = left;
            int greater = right;

            while (current <= greater)
            {
                int comparison = Compare(points[current], pivot);

                if (comparison < 0)
                {
                    (points[less], points[current]) =
                        (points[current], points[less]);

                    less++;
                    current++;
                }
                else if (comparison > 0)
                {
                    (points[current], points[greater]) =
                        (points[greater], points[current]);

                    greater--;
                }
                else
                {
                    current++;
                }
            }

            if (k - 1 < less)
                right = less - 1;
            else if (k - 1 > greater)
                left = greater + 1;
            else
                break;
        }

        Array.Sort(points, 0, k,
            Comparer<(long X, long Y, int Index, long Distance)>.Create(Compare));

        Console.WriteLine("Задача 6:");

        for (int i = 0; i < k; i++)
        {
            Console.WriteLine(
                $"{points[i].X} {points[i].Y} {points[i].Index}");
        }
    }

    static int Compare(
        (long X, long Y, int Index, long Distance) a,
        (long X, long Y, int Index, long Distance) b)
    {
        int result = a.Distance.CompareTo(b.Distance);

        if (result != 0)
            return result;

        result = a.X.CompareTo(b.X);

        if (result != 0)
            return result;

        result = a.Y.CompareTo(b.Y);

        if (result != 0)
            return result;

        return a.Index.CompareTo(b.Index);
    }
}