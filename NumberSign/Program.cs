using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberSign
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите одно целое число для проверки отрицательное оно, положительное или ноль");
            int n = int.Parse(Console.ReadLine());

            int[] array = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"array({i})");
                array[i] = int.Parse(Console.ReadLine());
            }

            for (int i = 0; i < n; i++)
            {
                string result = array[i] > 0 ? "Положительное" : array[i] < 0 ? "Отрицательное" : "Ноль";
                Console.WriteLine(result);
            }
        }
    }
}
