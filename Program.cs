using System.Diagnostics;
using ConsoleAppDPSA_LR2;

internal class Program
{
    private static void Main(string[] args)
    {
        int countel = 100000000;
        List<int> randomList = GenerateRandomIntList(countel, countel * (-1), countel);

        long fibonacciTotalTime = 0;
        long hashTableTotalTime = 0;
        long standardTotalTime = 0;

        int searchValue = randomList[80000000];

        //Поиск методом Фибоначи
        Console.WriteLine($"\nПоиск методом Фибоначи");
        Console.Write($"Поиск элемента {searchValue}:");
        FibonacciSearch fibSearch = new FibonacciSearch(randomList);
        var stopwatch = Stopwatch.StartNew();
        int index = fibSearch.Search(searchValue);
        Console.WriteLine($" индекс = {index}");
        fibonacciTotalTime += stopwatch.ElapsedTicks;

        //Поиск методом цепочек
        Console.WriteLine($"\nПоиск методом цепочек");
        Console.Write($"Поиск элемента {searchValue}:");
        ChainingHashTable hashTable = new ChainingHashTable(randomList);
        stopwatch = Stopwatch.StartNew();
        index = hashTable.GetElementIndex(searchValue);
        int bucket = hashTable.GetBucketIndex(searchValue);
        Console.WriteLine($" корзина = {bucket} индекс = {index} ");
        hashTableTotalTime += stopwatch.ElapsedTicks;

        //Стандартный поиск BinarySearch
        Console.WriteLine($"\nСтандартный поиск BinarySearch");
        Console.Write($"Поиск элемента {searchValue}:");
        stopwatch = Stopwatch.StartNew();
        index = randomList.BinarySearch(searchValue);
        Console.WriteLine($" индекс = {index}");
        standardTotalTime += stopwatch.ElapsedTicks;


        Console.WriteLine("ВРЕМЯ ВЫПОЛНЕНИЯ:");
        Console.WriteLine($"Поиск методом Фибоначчи: {fibonacciTotalTime} тиков");
        Console.WriteLine($"Поиск методом цепочек: {hashTableTotalTime} тиков");
        Console.WriteLine($"Стандартный поиск BinarySearch: {standardTotalTime} тиков");
    }
    public static List<int> GenerateRandomIntList(int count, int minValue, int maxValue)
    {
        Random random = new Random();
        List<int> list = new List<int>();
        for (int i = 0; i < count; i++)
        {
            list.Add(random.Next(minValue, maxValue));
        }
        list.Sort();
        return list;
    }
}