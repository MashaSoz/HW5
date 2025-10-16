using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace TUMAKOV
{
    internal class Tumakov5
    {
        //1
        static void CountLett(char[] chars, out int vowelCount, out int consonantCount)
        {
            vowelCount = 0;
            consonantCount = 0;

            char[] vowels = { 'а', 'е', 'ё', 'и', 'о', 'у', 'ы', 'э', 'ю', 'я',
                         'a', 'e', 'i', 'o', 'u', 'y' };

            foreach (char c in chars)
            {
                if (char.IsLetter(c))
                {
                    char lowerChar = char.ToLower(c);

                    if (Array.IndexOf(vowels, lowerChar) != -1)
                    {
                        vowelCount++;
                    }
                    else
                    {
                        consonantCount++;
                    }
                }
            }
        }
        //2

        static int[,] Multiply(int[,] a, int[,] b)
        {
            int rowsA = a.GetLength(0);
            int colsA = a.GetLength(1);
            int rowsB = b.GetLength(0);
            int colsB = b.GetLength(1);
            if (colsA != rowsB)
                throw new ArgumentException("Нельзя умножить.");
            int[,] result = new int[rowsA, colsB];
            for (int i = 0; i < rowsA; i++)
                for (int j = 0; j < colsB; j++)
                {
                    int sum = 0;
                    for (int k = 0; k < colsA; k++)
                        sum += a[i, k] * b[k, j];
                    result[i, j] = sum;
                }
            return result;
        }

        static void Print(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    Console.Write($"{matrix[i, j],6}");
                Console.WriteLine();
            }
        }
        //3

        static int[,] GenTemp()
        {
            int[,] temp = new int[12, 30];
            Random rand = new Random();

            for (int month = 0; month < 12; month++)
            {
                for (int day = 0; day < 30; day++)
                {
                    temp[month, day] = rand.Next(-30, 35);
                }
            }

            return temp;
        }

        static double[] CalcAverage(int[,] temp)
        {
            double[] average = new double[12];

            for (int month = 0; month < 12; month++)
            {
                int sum = 0;

                for (int day = 0; day < 30; day++)
                {
                    sum += temp[month, day];
                }

                average[month] = (double)sum / 30;
            }

            return average;
        }

        static void PrintAverage(double[] average)
        {
            string[] months = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
                          "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };

            for (int i = 0; i < 12; i++)
            {
                Console.WriteLine($"{months[i]}: {average[i]:F1}°C");
            }
        }

        static void SortAndPrint(double[] average)
        {
            Array.Sort(average);

            Console.WriteLine("\nОтсортированные температуры:");
            foreach (double temp in average)
            {
                Console.WriteLine($"{temp:F1}°C");
            }
        }
        static void Main(string[] args)
        {
            //1
            Console.WriteLine("Упр 6.1\n");

            string fileName = "nomer1.txt";
            string text = File.ReadAllText(fileName);
            char[] charArray = text.ToCharArray();

            CountLett(charArray, out int vowels, out int consonants);

            Console.WriteLine($"Гласные: {vowels}");
            Console.WriteLine($"Согласные: {consonants}");

            //2
            Console.WriteLine("Упр 6.2\n");
            int[,] A = { { 1, 2, 3 }, { 7, 5, 8 } };
            int[,] B = { { 5, 2 }, { 11, 10 }, { 20, 22 } };
            Console.WriteLine("Матрица A:");
            Print(A);
            Console.WriteLine("Матрица B:");
            Print(B);
            int[,] C = Multiply(A, B);
            Console.WriteLine("A * B:");
            Print(C);

            //3
            Console.WriteLine("Упр 6.3\n");
            int[,] temperature = GenTemp();
            double[] average = CalcAverage(temperature);
            PrintAverage(average);
            SortAndPrint(average);

        }

    }
}
