using System;
using System.Linq;

namespace Task4
{
    public static class CustomSorter
    {
        public static int[] SortByDigitSumAscending(int[] array)
        {
            return array.OrderBy(SumHelper.SumOfDigits).ToArray();
        }
        public static int[] SortByDigitSumDescending(int[] array)
        {
            return array.OrderByDescending(SumHelper.SumOfDigits).ToArray();
        }

        public static void PrintSortedAscending(int[] array)
        {
            Console.WriteLine("Сортировка по возрастанию суммы цифр:");
            var sorted = SortByDigitSumAscending(array);
            Console.WriteLine(string.Join(", ", sorted));
            Console.WriteLine();
        }



        public static void PrintSortedDescending(int[] array)
        {
            Console.WriteLine("Сортировка по убыванию суммы цифр:");
            var sorted = SortByDigitSumDescending(array);
            Console.WriteLine(string.Join(", ", sorted));
            Console.WriteLine();
        }
    }
}
