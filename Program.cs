using System.Diagnostics.CodeAnalysis;
using System.Xml.Linq;

namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] grades = new int[2, 3] { { 54, 68, 93 }, { 67, 78, 89 } };
            int totalSum = 0;
            foreach (int grade in grades)
            {
                Console.WriteLine(grade);
                totalSum += grade;
            }
            Console.WriteLine($"總和: {totalSum}"); // 輸出: 總和: 449


        }

    }
}
