using System.Threading;
using System;

namespace Lab1_thread_C_
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number of threads: ");
            int threadsCount = int.Parse(Console.ReadLine());

            BreakThread breakThread = new BreakThread(threadsCount);

            for (int i = 0; i < threadsCount; i++)
            {
                int step = (i + 1) * 2;
                SumThread sumThread = new SumThread(i, step, breakThread);
                new Thread(sumThread.Run).Start();
            }

            new Thread(breakThread.Run).Start();
        }
    }
}