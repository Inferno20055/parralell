using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using static System.Console;
namespace parralell
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //задание 1
            Task task1 = new Task(()=> ShowTime());
            task1.Start();

            Task task2 =  Task.Factory.StartNew(() => ShowTime());
            

            Task task3= Task.Run(()=> ShowTime());
            

            Task.WaitAny(task1,task2,task3);

            WriteLine("Потоки завершили свою работу");
            ReadKey();
            //задания 2-3
            int lowerBound = 0;
            int upperBound = 1000;

            Task<List<int>> primerTask = Task.Run(() => FindPrimes(lowerBound, upperBound));

            List<int> primers = primerTask.Result;

            WriteLine($"Количество простых чисел между{lowerBound} и {upperBound} : {primers.Count}");
            WriteLine();
            foreach(int prime in primers){ 
                WriteLine(prime);
            }
            WriteLine("Обработка завершина.");
            ReadKey();
            //zadanie 4
            int[] array = { 5, 8, 12, 3, 7, 20, 15, 6 };

            Task<int> minTask = Task.Run(() => Min(array));
            Task<int> maxTask = Task.Run(() => Max(array));
            Task<double> avgTask = Task.Run(() => Average(array));
            Task<int> sumTask = Task.Run(() => Sum(array));

            Task.WaitAll(minTask, maxTask, avgTask, sumTask);

            int min = minTask.Result;
            int max = maxTask.Result;
            double average = avgTask.Result;
            int sum = sumTask.Result;

            WriteLine($"Минимум: {min}");
            WriteLine($"Максимум: {max}");
            WriteLine($"Среднее: {average}");
            WriteLine($"Сумма: {sum}");

            WriteLine("Завершено. Нажмите любую клавишу для выхода.");
            ReadKey();
            //zadanie 5
            int searchValue = 3; 

            Task<int[]> removeDuplicatesTask = Task.Run(() => RemoveDuplicates(array));

            Task<int[]> sortedTask = removeDuplicatesTask.ContinueWith(prevTask =>
            {
                int[] result = prevTask.Result;
                Array.Sort(result);
                return result;
            });

            Task<int> searchTask = sortedTask.ContinueWith(prevTask =>
            {
                int[] sortedArray = prevTask.Result;
                int index = BinarySearch(sortedArray, searchValue);
                return index;
            });

            int resultIndex = searchTask.Result;

            WriteLine($"Найдено значение {searchValue} на позиции: {resultIndex}");
            if (resultIndex == -1)
                WriteLine("Значение не найдено.");

            WriteLine("Обработка завершена. Нажмите любую клавишу для выхода.");
            ReadKey();
        }
        static int[] RemoveDuplicates(int[] arr)
        {
            return arr.Distinct().ToArray();
        }

        static int BinarySearch(int[] arr, int value)
        {
            int left = 0, right = arr.Length - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (arr[mid] == value)
                    return mid;
                else if (arr[mid] < value)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1; 
        }
        static int Min(int[] arr)
        {
            int minVal = arr[0];
            foreach (var item in arr)
            {
                if (item < minVal)
                    minVal = item;
            }
            return minVal;
        }

        static int Max(int[] arr)
        {
            int maxVal = arr[0];
            foreach (var item in arr)
            {
                if (item > maxVal)
                    maxVal = item;
            }
            return maxVal;
        }

        static double Average(int[] arr)
        {
            double sum = 0;
            foreach (var item in arr)
            {
                sum += item;
            }
            return sum / arr.Length;
        }

        static int Sum(int[] arr)
        {
            int total = 0;
            foreach (var item in arr)
            {
                total += item;
            }
            return total;
        }
        static List<int> FindPrimes(int start, int end)
        {
            List<int> primes = new List<int>();
            for (int num = start; num <= end; num++)
            {
                if (IsPrime(num))
                {
                    primes.Add(num);
                }
            }
            return primes;
        }

        static bool IsPrime(int number)
        {
            if (number < 2) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0)
                    return false;
            }
            return true;
        }
        static void ShowTime() {
            WriteLine($"Текущая дата и время: {DateTime.Now}");   
        }
    }
}
