////////using System;
////////using System.Collections.Generic;
////////using System.Diagnostics;
////////using System.IO;
////////using System.Linq;

////////namespace BinaryTreeSort
////////{
////////    // Узел бинарного дерева
////////    public class TreeNode
////////    {
////////        public int Value { get; set; }      // Значение узла
////////        public TreeNode Left { get; set; }  // Левый потомок
////////        public TreeNode Right { get; set; } // Правый потомок

////////        public TreeNode(int value)
////////        {
////////            Value = value;
////////            Left = null;
////////            Right = null;
////////        }
////////    }

////////    // Бинарное дерево поиска
////////    public class BinarySearchTree
////////    {
////////        private TreeNode root;                          // Корень дерева
////////        public int InsertComparisonCount { get; private set; }   // Счётчик сравнений при одной вставке
////////        public int TotalComparisonCount { get; private set; }    // Общий счётчик сравнений

////////        public BinarySearchTree()
////////        {
////////            root = null;
////////            InsertComparisonCount = 0;
////////            TotalComparisonCount = 0;
////////        }

////////        // Вставка значения в дерево
////////        public void Insert(int value)
////////        {
////////            InsertComparisonCount = 0;
////////            root = InsertRec(root, value);
////////            TotalComparisonCount += InsertComparisonCount;
////////        }

////////        // Рекурсивная вставка
////////        private TreeNode InsertRec(TreeNode node, int value)
////////        {
////////            if (node == null)
////////            {
////////                return new TreeNode(value);
////////            }

////////            InsertComparisonCount++; // Увеличиваем счётчик сравнений

////////            if (value < node.Value)
////////            {
////////                node.Left = InsertRec(node.Left, value);
////////            }
////////            else if (value > node.Value)
////////            {
////////                node.Right = InsertRec(node.Right, value);
////////            }
////////            // Если значение равно - игнорируем (или можно добавить счётчик)

////////            return node;
////////        }

////////        // Центрированный обход (симметричный обход)
////////        public List<int> InorderTraversal()
////////        {
////////            List<int> result = new List<int>();
////////            InorderRec(root, result);
////////            return result;
////////        }

////////        private void InorderRec(TreeNode node, List<int> result)
////////        {
////////            if (node != null)
////////            {
////////                InorderRec(node.Left, result);
////////                result.Add(node.Value);
////////                InorderRec(node.Right, result);
////////            }
////////        }

////////        // Сброс счётчиков
////////        public void ResetCounters()
////////        {
////////            InsertComparisonCount = 0;
////////            TotalComparisonCount = 0;
////////        }
////////    }

////////    // Сортировщик бинарным деревом
////////    public class TreeSorter
////////    {
////////        private BinarySearchTree bst;
////////        private Stopwatch stopwatch;

////////        public long ElapsedMilliseconds { get; private set; }   // Время выполнения (мс)
////////        public int TotalComparisons { get; private set; }       // Общее количество сравнений
////////        public int ElementCount { get; private set; }           // Количество элементов

////////        public TreeSorter()
////////        {
////////            bst = new BinarySearchTree();
////////            stopwatch = new Stopwatch();
////////        }

////////        // Сортировка массива
////////        public List<int> Sort(int[] data)
////////        {
////////            ElementCount = data.Length;
////////            bst.ResetCounters();

////////            stopwatch.Reset();
////////            stopwatch.Start();

////////            // Вставляем все элементы в дерево
////////            foreach (int value in data)
////////            {
////////                bst.Insert(value);
////////            }

////////            // Получаем отсортированный результат через центрированный обход
////////            List<int> sorted = bst.InorderTraversal();

////////            stopwatch.Stop();

////////            ElapsedMilliseconds = stopwatch.ElapsedMilliseconds;
////////            TotalComparisons = bst.TotalComparisonCount;

////////            return sorted;
////////        }

////////        // Получение метрик (время, сравнения, количество)
////////        public (long timeMs, int comparisons, int count) GetMetrics()
////////        {
////////            return (ElapsedMilliseconds, TotalComparisons, ElementCount);
////////        }
////////    }

////////    // Генератор тестовых данных
////////    public static class DataGenerator
////////    {
////////        private static Random random = new Random();

////////        // Генерация случайного массива
////////        public static int[] GenerateRandom(int size, int minValue = 1, int maxValue = 100000)
////////        {
////////            int[] data = new int[size];
////////            for (int i = 0; i < size; i++)
////////            {
////////                data[i] = random.Next(minValue, maxValue);
////////            }
////////            return data;
////////        }

////////        // Генерация отсортированного массива (худший случай)
////////        public static int[] GenerateSorted(int size)
////////        {
////////            int[] data = new int[size];
////////            for (int i = 0; i < size; i++)
////////            {
////////                data[i] = i + 1;
////////            }
////////            return data;
////////        }

////////        // Генерация обратно отсортированного массива (худший случай)
////////        public static int[] GenerateReverseSorted(int size)
////////        {
////////            int[] data = new int[size];
////////            for (int i = 0; i < size; i++)
////////            {
////////                data[i] = size - i;
////////            }
////////            return data;
////////        }

////////        // Сохранение массива в файл
////////        public static void SaveToFile(int[] data, string filePath)
////////        {
////////            File.WriteAllLines(filePath, data.Select(x => x.ToString()));
////////        }

////////        // Загрузка массива из файла
////////        public static int[] LoadFromFile(string filePath)
////////        {
////////            return File.ReadAllLines(filePath)
////////                       .Where(line => !string.IsNullOrWhiteSpace(line))
////////                       .Select(int.Parse)
////////                       .ToArray();
////////        }
////////    }

////////    // Исполнитель экспериментов
////////    public class ExperimentRunner
////////    {
////////        private TreeSorter sorter;
////////        private List<(int size, long time, int comparisons, string dataType)> results;

////////        public ExperimentRunner()
////////        {
////////            sorter = new TreeSorter();
////////            results = new List<(int size, long time, int comparisons, string dataType)>();
////////        }

////////        // Запуск одного эксперимента
////////        public void RunSingleExperiment(int[] data, string dataType)
////////        {
////////            List<int> sorted = sorter.Sort(data);
////////            var (time, comparisons, count) = sorter.GetMetrics();

////////            results.Add((count, time, comparisons, dataType));

////////            Console.WriteLine($"Тип данных: {dataType}, Размер: {count}, Время: {time}мс, Сравнений: {comparisons}");
////////        }

////////        // Запуск серии экспериментов
////////        public void RunExperiments(int[] sizes, int runsPerSize = 3)
////////        {
////////            Console.WriteLine("Начало эксперимента...");
////////            Console.WriteLine("==================================================");

////////            foreach (int size in sizes)
////////            {
////////                Console.WriteLine($"\n--- Размер: {size} ---");

////////                // Случайные данные
////////                for (int run = 0; run < runsPerSize; run++)
////////                {
////////                    int[] randomData = DataGenerator.GenerateRandom(size);
////////                    RunSingleExperiment(randomData, $"Случайные данные_{run + 1}");
////////                }

////////                // Отсортированные данные (худший случай)
////////                int[] sortedData = DataGenerator.GenerateSorted(size);
////////                RunSingleExperiment(sortedData, "Отсортированные данные");

////////                // Обратно отсортированные данные (худший случай)
////////                int[] reverseData = DataGenerator.GenerateReverseSorted(size);
////////                RunSingleExperiment(reverseData, "Обратно отсортированные данные");
////////            }

////////            Console.WriteLine("\nЭксперимент завершён!");
////////        }

////////        // Экспорт результатов в CSV файл
////////        public void ExportToCSV(string filePath)
////////        {
////////            using (var writer = new StreamWriter(filePath))
////////            {
////////                writer.WriteLine("Размер данных,Время(мс),Количество сравнений,Тип данных");
////////                foreach (var result in results)
////////                {
////////                    writer.WriteLine($"{result.size},{result.time},{result.comparisons},{result.dataType}");
////////                }
////////            }
////////            Console.WriteLine($"Результаты экспортированы в: {filePath}");
////////        }

////////        // Получение результатов
////////        public List<(int size, long time, int comparisons, string dataType)> GetResults()
////////        {
////////            return results;
////////        }
////////    }

////////    // Главная программа
////////    class Program
////////    {
////////        static void Main(string[] args)
////////        {
////////            Console.WriteLine("Текущая директория: " + Environment.CurrentDirectory);
////////            Console.WriteLine("=== Эксперимент: Сортировка бинарным деревом ===");

////////            // Размеры тестовых данных
////////            int[] sizes = { 100, 500, 1000 };

////////            ExperimentRunner runner = new ExperimentRunner();
////////            runner.RunExperiments(sizes, runsPerSize: 3);
////////            runner.ExportToCSV("binary_tree_sort_results.csv");

////////            // Генерация тестовых файлов
////////            Console.WriteLine("\nГенерация тестовых файлов...");
////////            foreach (int size in sizes)
////////            {
////////                int[] randomData = DataGenerator.GenerateRandom(size);
////////                DataGenerator.SaveToFile(randomData, $"data_random_{size}.txt");

////////                int[] sortedData = DataGenerator.GenerateSorted(size);
////////                DataGenerator.SaveToFile(sortedData, $"data_sorted_{size}.txt");

////////                int[] reverseData = DataGenerator.GenerateReverseSorted(size);
////////                DataGenerator.SaveToFile(reverseData, $"data_reverse_{size}.txt");
////////            }
////////            Console.WriteLine("Генерация тестовых файлов завершена!");

////////            Console.WriteLine("\nНажмите любую клавишу для выхода...");
////////            Console.ReadKey();
////////        }
////////    }
////////}


//////////// Узел дерева
//////////class TreeNode { public int val; public TreeNode left, right; public TreeNode(int v) { val = v; } }

//////////// Бинарное дерево поиска
//////////class BST
//////////{
//////////    TreeNode root;
//////////    public int comparisons;  // счётчик сравнений

//////////    // Вставка
//////////    public void Insert(int value)
//////////    {
//////////        int c = 0;
//////////        root = InsertRec(root, value, ref c);
//////////        comparisons += c;
//////////    }

//////////    TreeNode InsertRec(TreeNode node, int value, ref int c)
//////////    {
//////////        if (node == null) return new TreeNode(value);
//////////        c++;
//////////        if (value < node.val) node.left = InsertRec(node.left, value, ref c);
//////////        else if (value > node.val) node.right = InsertRec(node.right, value, ref c);
//////////        return node;
//////////    }

//////////    // Сортировка (центрированный обход)
//////////    public List<int> Sort()
//////////    {
//////////        var result = new List<int>();
//////////        Inorder(root, result);
//////////        return result;
//////////    }

//////////    void Inorder(TreeNode node, List<int> result)
//////////    {
//////////        if (node == null) return;
//////////        Inorder(node.left, result);
//////////        result.Add(node.val);
//////////        Inorder(node.right, result);
//////////    }

//////////    public void Reset() { comparisons = 0; root = null; }
//////////}

//////////// Сортировщик с измерением
//////////class Sorter
//////////{
//////////    public (long ms, int comps, int count) Sort(int[] data)
//////////    {
//////////        var bst = new BST();
//////////        var sw = Stopwatch.StartNew();

//////////        foreach (var x in data) bst.Insert(x);
//////////        var sorted = bst.Sort();  // результат (можно не использовать)

//////////        sw.Stop();
//////////        return (sw.ElapsedMilliseconds, bst.comparisons, data.Length);
//////////    }
//////////}

//////////// Генерация данных
//////////static class Generator
//////////{
//////////    static Random rnd = new Random();
//////////    public static int[] Random(int n) => Enumerable.Range(0, n).Select(_ => rnd.Next(1, 100000)).ToArray();
//////////    public static int[] Sorted(int n) => Enumerable.Range(1, n).ToArray();
//////////    public static int[] Reverse(int n) => Enumerable.Range(1, n).Reverse().ToArray();
//////////}

//////////// Эксперимент
//////////class Program
//////////{
//////////    static void Main()
//////////    {
//////////        var results = new List<string> { "Размер,Время(мс),Сравнения,Тип" };
//////////        int[] sizes = { 100, 500, 1000 };

//////////        foreach (int n in sizes)
//////////        {
//////////            // Случайные данные (3 раза)
//////////            for (int i = 0; i < 3; i++)
//////////            {
//////////                var (ms, comps, _) = new Sorter().Sort(Generator.Random(n));
//////////                results.Add($"{n},{ms},{comps},Случайные_{i + 1}");
//////////            }

//////////            // Отсортированные данные
//////////            var (ms1, comps1, _) = new Sorter().Sort(Generator.Sorted(n));
//////////            results.Add($"{n},{ms1},{comps1},Отсортированные");

//////////            // Обратно отсортированные данные
//////////            var (ms2, comps2, _) = new Sorter().Sort(Generator.Reverse(n));
//////////            results.Add($"{n},{ms2},{comps2},Обратно_отсортированные");
//////////        }

//////////        File.WriteAllLines("results.csv", results);
//////////        Console.WriteLine("Готово! Результаты в файле: results.csv");
//////////        Console.ReadKey();
//////////    }
//////////}
////////using System;
////////using System.Collections.Generic;
////////using System.Diagnostics;
////////using System.IO;
////////using System.Linq;

////////namespace BinaryTreeSort
////////{
////////    // 节点
////////    class TreeNode { public int val; public TreeNode left, right; public TreeNode(int v) { val = v; } }

////////    // 二叉搜索树
////////    class BST
////////    {
////////        TreeNode root;
////////        public int comparisons;
////////        public void Insert(int v) { int c = 0; root = Ins(root, v, ref c); comparisons += c; }
////////        TreeNode Ins(TreeNode n, int v, ref int c)
////////        {
////////            if (n == null) return new TreeNode(v);
////////            c++;
////////            if (v < n.val) n.left = Ins(n.left, v, ref c);
////////            else if (v > n.val) n.right = Ins(n.right, v, ref c);
////////            return n;
////////        }
////////        public void Reset() { comparisons = 0; root = null; }
////////    }

////////    // 排序器
////////    class Sorter
////////    {
////////        public (long ms, int comps) Sort(int[] data)
////////        {
////////            var bst = new BST();
////////            var sw = Stopwatch.StartNew();
////////            foreach (var x in data) bst.Insert(x);
////////            sw.Stop();
////////            return (sw.ElapsedMilliseconds, bst.comparisons);
////////        }
////////    }

////////    // 数据生成器
////////    static class Gen
////////    {
////////        static Random rnd = new Random();
////////        public static int[] Random(int n) => Enumerable.Range(0, n).Select(_ => rnd.Next(1, 100000)).ToArray();
////////        public static int[] Sorted(int n) => Enumerable.Range(1, n).ToArray();
////////        public static int[] Reverse(int n) => Enumerable.Range(1, n).Reverse().ToArray();
////////    }

////////    class Program
////////    {
////////        static void Main()
////////        {
////////            // 多种数据规模
////////            int[] sizes = { 100, 200, 500, 800, 1000, 2000, 5000, 10000 };

////////            var results = new List<string>();
////////            results.Add("规模,时间(ms),比较次数,数据类型");

////////            Console.WriteLine("=== 二叉树排序实验 ===");
////////            Console.WriteLine($"数据规模: {string.Join(", ", sizes)}");
////////            Console.WriteLine("开始实验...\n");

////////            foreach (int n in sizes)
////////            {
////////                Console.Write($"处理规模 {n}... ");

////////                // 随机数据 - 运行3次取平均值
////////                long totalTime = 0;
////////                int totalComps = 0;
////////                for (int i = 0; i < 3; i++)
////////                {
////////                    var (ms, comps) = new Sorter().Sort(Gen.Random(n));
////////                    totalTime += ms;
////////                    totalComps += comps;
////////                }
////////                long avgTime = totalTime / 3;
////////                int avgComps = totalComps / 3;
////////                results.Add($"{n},{avgTime},{avgComps},随机");

////////                // 已排序数据（最坏情况）
////////                var (msSorted, compsSorted) = new Sorter().Sort(Gen.Sorted(n));
////////                results.Add($"{n},{msSorted},{compsSorted},已排序");

////////                // 逆序数据（最坏情况）
////////                var (msReverse, compsReverse) = new Sorter().Sort(Gen.Reverse(n));
////////                results.Add($"{n},{msReverse},{compsReverse},逆序");

////////                Console.WriteLine($"完成 (随机: {avgTime}ms / {avgComps}次比较)");
////////            }

////////            // 保存到桌面
////////            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
////////            string filePath = Path.Combine(desktop, "binary_tree_sort_results.csv");
////////            File.WriteAllLines(filePath, results);

////////            Console.WriteLine($"\n结果已保存到: {filePath}");
////////            Console.WriteLine("\n按任意键退出...");
////////            Console.ReadKey();
////////        }
////////    }
////////}
//////using System;
//////using System.Collections.Generic;
//////using System.Diagnostics;
//////using System.IO;
//////using System.Linq;

//////namespace BinaryTreeSort
//////{
//////    // 节点
//////    class TreeNode
//////    {
//////        public int val;
//////        public TreeNode left, right;
//////        public TreeNode(int v) { val = v; }
//////    }

//////    // 二叉搜索树
//////    class BST
//////    {
//////        TreeNode root;
//////        public int comparisons;

//////        public void Insert(int v)
//////        {
//////            int c = 0;
//////            root = Ins(root, v, ref c);
//////            comparisons += c;
//////        }

//////        TreeNode Ins(TreeNode n, int v, ref int c)
//////        {
//////            if (n == null) return new TreeNode(v);
//////            c++;
//////            if (v < n.val) n.left = Ins(n.left, v, ref c);
//////            else if (v > n.val) n.right = Ins(n.right, v, ref c);
//////            return n;
//////        }

//////        public void Reset() { comparisons = 0; root = null; }
//////    }

//////    // 排序器
//////    class Sorter
//////    {
//////        public (long timeMs, int iterations) Sort(int[] data)
//////        {
//////            var bst = new BST();
//////            var sw = Stopwatch.StartNew();
//////            foreach (var x in data) bst.Insert(x);
//////            sw.Stop();
//////            return (sw.ElapsedMilliseconds, bst.comparisons);
//////        }
//////    }

//////    // 数据生成器
//////    static class Gen
//////    {
//////        static Random rnd = new Random();
//////        public static int[] Random(int n) => Enumerable.Range(0, n).Select(_ => rnd.Next(1, 100000)).ToArray();
//////        public static int[] Sorted(int n) => Enumerable.Range(1, n).ToArray();
//////        public static int[] Reverse(int n) => Enumerable.Range(1, n).Reverse().ToArray();
//////    }

//////    class Program
//////    {
//////        static void Main()
//////        {
//////            // 数据规模
//////            int[] sizes = { 100, 200, 500, 800, 1000, 2000, 5000, 10000 };

//////            // 存储结果：时间,规模,比较次数,规模
//////            var results = new List<string>();
//////            results.Add("时间(ms),数据规模,比较次数,数据规模");

//////            Console.WriteLine("=== 二叉树排序实验 ===");
//////            Console.WriteLine($"数据规模: {string.Join(", ", sizes)}");
//////            Console.WriteLine("开始实验...\n");

//////            foreach (int n in sizes)
//////            {
//////                Console.Write($"处理 {n} 个数据... ");

//////                // 随机数据（运行3次取平均）
//////                long totalTime = 0;
//////                int totalIter = 0;
//////                for (int i = 0; i < 3; i++)
//////                {
//////                    var (time, iter) = new Sorter().Sort(Gen.Random(n));
//////                    totalTime += time;
//////                    totalIter += iter;
//////                }
//////                long avgTime = totalTime / 3;
//////                int avgIter = totalIter / 3;
//////                results.Add($"{avgTime},{n},{avgIter},{n}");

//////                // 已排序数据
//////                var (timeSorted, iterSorted) = new Sorter().Sort(Gen.Sorted(n));
//////                results.Add($"{timeSorted},{n},{iterSorted},{n}");

//////                // 逆序数据
//////                var (timeReverse, iterReverse) = new Sorter().Sort(Gen.Reverse(n));
//////                results.Add($"{timeReverse},{n},{iterReverse},{n}");

//////                Console.WriteLine($"完成 (随机: {avgTime}ms, {avgIter}次迭代)");
//////            }

//////            // 保存到桌面
//////            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
//////            string filePath = Path.Combine(desktop, "tree_sort_results.csv");
//////            File.WriteAllLines(filePath, results);

//////            Console.WriteLine($"\n结果已保存到: {filePath}");
//////            Console.WriteLine("\n按任意键退出...");
//////            Console.ReadKey();
//////        }
//////    }
//////}
////using System;
////using System.Collections.Generic;
////using System.Diagnostics;
////using System.IO;
////using System.Linq;

////namespace BinaryTreeSort
////{
////    // 二叉树节点
////    class TreeNode
////    {
////        public int val;
////        public TreeNode left, right;
////        public TreeNode(int v) { val = v; left = null; right = null; }
////    }

////    // 二叉搜索树
////    class BST
////    {
////        private TreeNode root;
////        public int comparisons;  // 迭代次数（比较次数）

////        // 插入节点
////        public void Insert(int v)
////        {
////            int c = 0;
////            root = InsertRec(root, v, ref c);
////            comparisons += c;
////        }

////        private TreeNode InsertRec(TreeNode node, int v, ref int c)
////        {
////            if (node == null) return new TreeNode(v);
////            c++;  // 增加比较次数
////            if (v < node.val) node.left = InsertRec(node.left, v, ref c);
////            else if (v > node.val) node.right = InsertRec(node.right, v, ref c);
////            return node;
////        }

////        // 重置计数器
////        public void Reset()
////        {
////            comparisons = 0;
////            root = null;
////        }
////    }

////    // 排序器（带测量功能）
////    class Sorter
////    {
////        public (long timeMs, int iterations) Sort(int[] data)
////        {
////            var bst = new BST();
////            var sw = Stopwatch.StartNew();

////            // 插入所有元素
////            foreach (int x in data)
////            {
////                bst.Insert(x);
////            }

////            sw.Stop();
////            return (sw.ElapsedMilliseconds, bst.comparisons);
////        }
////    }

////    // 数据生成器
////    static class DataGenerator
////    {
////        private static Random rnd = new Random();

////        // 生成随机数组
////        public static int[] Random(int size, int minValue = 1, int maxValue = 100000)
////        {
////            int[] data = new int[size];
////            for (int i = 0; i < size; i++)
////            {
////                data[i] = rnd.Next(minValue, maxValue);
////            }
////            return data;
////        }

////        // 生成已排序数组（最坏情况）
////        public static int[] Sorted(int size)
////        {
////            int[] data = new int[size];
////            for (int i = 0; i < size; i++)
////            {
////                data[i] = i + 1;
////            }
////            return data;
////        }

////        // 生成逆序数组（最坏情况）
////        public static int[] ReverseSorted(int size)
////        {
////            int[] data = new int[size];
////            for (int i = 0; i < size; i++)
////            {
////                data[i] = size - i;
////            }
////            return data;
////        }
////    }

////    class Program
////    {
////        static void Main(string[] args)
////        {
////            Console.WriteLine("=== 二叉树排序实验 ===");
////            Console.WriteLine();

////            // 数据规模（从小到大排列，避免回弯）
////            int[] sizes = { 100, 200, 500, 800, 1000, 2000, 5000, 10000 };

////            // 存储结果：时间,数据规模,比较次数,数据规模,数据类型
////            var results = new List<string>();
////            results.Add("时间(ms),数据规模,比较次数,数据规模,数据类型");

////            Console.WriteLine($"测试规模: {string.Join(" → ", sizes)}");
////            Console.WriteLine();

////            foreach (int n in sizes)
////            {
////                Console.Write($"正在测试 {n} 个数据... ");

////                // ========== 随机数据（运行3次取平均值）==========
////                long totalTime = 0;
////                int totalIter = 0;
////                for (int i = 0; i < 3; i++)
////                {
////                    int[] randomData = DataGenerator.Random(n);
////                    var (time, iter) = new Sorter().Sort(randomData);
////                    totalTime += time;
////                    totalIter += iter;
////                }
////                long avgTime = totalTime / 3;
////                int avgIter = totalIter / 3;
////                results.Add($"{avgTime},{n},{avgIter},{n},随机");

////                // ========== 已排序数据（最坏情况）==========
////                int[] sortedData = DataGenerator.Sorted(n);
////                var (timeSorted, iterSorted) = new Sorter().Sort(sortedData);
////                results.Add($"{timeSorted},{n},{iterSorted},{n},已排序");

////                // ========== 逆序数据（最坏情况）==========
////                int[] reverseData = DataGenerator.ReverseSorted(n);
////                var (timeReverse, iterReverse) = new Sorter().Sort(reverseData);
////                results.Add($"{timeReverse},{n},{iterReverse},{n},逆序");

////                Console.WriteLine($"完成 (随机: {avgTime}ms, {avgIter}次比较)");
////            }

////            Console.WriteLine();
////            Console.WriteLine("所有测试完成！");

////            // 保存到桌面
////            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
////            string filePath = Path.Combine(desktop, "binary_tree_sort_results.csv");
////            File.WriteAllLines(filePath, results);

////            Console.WriteLine($"结果已保存到: {filePath}");
////            Console.WriteLine();
////            Console.WriteLine("按任意键退出...");
////            Console.ReadKey();
////        }
////    }
////}
//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.IO;
//using System.Linq;

//namespace BinaryTreeSort
//{
//    class TreeNode
//    {
//        public int val;
//        public TreeNode left, right;
//        public TreeNode(int v) { val = v; }
//    }

//    class BST
//    {
//        private TreeNode root;
//        public int comparisons;

//        public void Insert(int v)
//        {
//            int c = 0;
//            root = InsertRec(root, v, ref c);
//            comparisons += c;
//        }

//        private TreeNode InsertRec(TreeNode node, int v, ref int c)
//        {
//            if (node == null) return new TreeNode(v);
//            c++;
//            if (v < node.val) node.left = InsertRec(node.left, v, ref c);
//            else if (v > node.val) node.right = InsertRec(node.right, v, ref c);
//            return node;
//        }

//        public void Reset() { comparisons = 0; root = null; }
//    }

//    class Sorter
//    {
//        public (long timeMs, int iterations) Sort(int[] data)
//        {
//            var bst = new BST();
//            var sw = Stopwatch.StartNew();
//            foreach (var x in data) bst.Insert(x);
//            sw.Stop();
//            return (sw.ElapsedMilliseconds, bst.comparisons);
//        }
//    }

//    static class Gen
//    {
//        static Random rnd = new Random();
//        public static int[] Random(int n) => Enumerable.Range(0, n).Select(_ => rnd.Next(1, 100000)).ToArray();
//    }

//    class Program
//    {
//        static void Main()
//        {
//            // 数据规模：从100到10000，每100一个点
//            int[] sizes = Enumerable.Range(100, 100).Select(x => x * 100).ToArray();

//            var results = new List<string>();
//            results.Add("数据规模,时间(ms),比较次数");

//            Console.WriteLine("=== 二叉树排序实验（随机数据）===");
//            Console.WriteLine($"测试规模: 100 → 200 → 300 → ... → 10000 (共100个点)");
//            Console.WriteLine("开始实验...\n");

//            foreach (int n in sizes)
//            {
//                Console.Write($"测试 {n,5} 个数据... ");

//                // 随机数据跑10次取平均
//                long totalTime = 0;
//                long totalIter = 0;
//                for (int i = 0; i < 10; i++)
//                {
//                    var (time, iter) = new Sorter().Sort(Gen.Random(n));
//                    totalTime += time;
//                    totalIter += iter;
//                }
//                double avgTime = totalTime / 10.0;
//                double avgIter = totalIter / 10.0;
//                results.Add($"{n},{avgTime:F2},{avgIter:F0}");

//                Console.WriteLine($"完成 (时间: {avgTime:F2}ms, 比较: {avgIter:F0}次)");
//            }

//            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
//            string filePath = Path.Combine(desktop, "tree_sort_random.csv");
//            File.WriteAllLines(filePath, results);

//            Console.WriteLine($"\n结果已保存到: {filePath}");
//            Console.WriteLine("按任意键退出...");
//            Console.ReadKey();
//        }
//    }
//}
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace BinaryTreeSort
{
    class TreeNode
    {
        public int val;
        public TreeNode left, right;
        public TreeNode(int v) { val = v; }
    }

    class BST
    {
        private TreeNode root;
        public int comparisons;

        public void Insert(int v)
        {
            int c = 0;
            root = InsertRec(root, v, ref c);
            comparisons += c;
        }

        private TreeNode InsertRec(TreeNode node, int v, ref int c)
        {
            if (node == null) return new TreeNode(v);
            c++;
            if (v < node.val) node.left = InsertRec(node.left, v, ref c);
            else if (v > node.val) node.right = InsertRec(node.right, v, ref c);
            return node;
        }

        public void Reset() { comparisons = 0; root = null; }
    }

    class Sorter
    {
        // 返回微秒和比较次数
        public (long microseconds, int iterations) Sort(int[] data)
        {
            var bst = new BST();
            var sw = Stopwatch.StartNew();
            foreach (var x in data) bst.Insert(x);
            sw.Stop();

            // 转换为微秒（1秒 = 1,000,000 微秒）
            long microseconds = sw.ElapsedTicks * 1_000_000 / Stopwatch.Frequency;
            return (microseconds, bst.comparisons);
        }
    }

    static class Gen
    {
        static Random rnd = new Random();
        public static int[] Random(int n) => Enumerable.Range(0, n).Select(_ => rnd.Next(1, 100000)).ToArray();
    }

    class Program
    {
        static void Main()
        {
            // 更大规模的数据，让时间更明显
            int[] sizes = {
                1000, 2000, 3000, 4000, 5000,
                6000, 7000, 8000, 9000, 10000,
                15000, 20000, 25000, 30000, 35000, 40000, 45000, 50000
            };

            var results = new List<string>();
            results.Add("数据规模,时间(微秒),比较次数");

            Console.WriteLine("=== 二叉树排序实验（随机数据）===");
            Console.WriteLine($"测试规模: {string.Join(", ", sizes)}");
            Console.WriteLine("开始实验...\n");

            foreach (int n in sizes)
            {
                Console.Write($"测试 {n,5} 个数据... ");

                // 跑 5 次取平均
                long totalTime = 0;
                long totalIter = 0;
                for (int i = 0; i < 5; i++)
                {
                    var (microsec, iter) = new Sorter().Sort(Gen.Random(n));
                    totalTime += microsec;
                    totalIter += iter;
                }
                double avgMicrosec = totalTime / 5.0;
                double avgIter = totalIter / 5.0;
                results.Add($"{n},{avgMicrosec:F0},{avgIter:F0}");

                Console.WriteLine($"完成 (时间: {avgMicrosec:F0}微秒 = {avgMicrosec / 1000:F2}毫秒, 比较: {avgIter:F0}次)");
            }

            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string filePath = Path.Combine(desktop, "tree_sort_random.csv");
            File.WriteAllLines(filePath, results);

            Console.WriteLine($"\n结果已保存到: {filePath}");
            Console.WriteLine("按任意键退出...");
            Console.ReadKey();
        }
    }
}