using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1
            int a = 5;
            int b = 10;
            Console.WriteLine($"Before Swap: a = {a}, b = {b}");
            Swap<int>(ref a, ref b);
            Console.WriteLine($"After Swap: a = {a}, b = {b}");

            // 2

            PriorityQueue<string> queue = new PriorityQueue<string>();
            queue.Enqueue("Task1", 1);
            queue.Enqueue("Task2", 3);
            queue.Enqueue("Task3", 2);

            Console.WriteLine($"Dequeue: {queue.Dequeue()}");
            Console.WriteLine($"Peek: {queue.Peek()}");
        }

        static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
    }
}
