using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1_thread_C_
{
    public class SumThread
    {
        private readonly int id;
        private readonly int step;
        private readonly BreakThread breakThread;

        public SumThread(int id, int step, BreakThread breakThread)
        {
            this.id = id;
            this.step = step;
            this.breakThread = breakThread;
        }

        public void Run()
        {
            long sum = 0;
            long current = 0;
            long count = 0;
            bool isStop = false;

            do
            {
                sum += current;
                current += step;
                count++;

                isStop = breakThread.IsCanBreak(id);
            } while (!isStop);

            Console.WriteLine($"{id + 1} - {sum} - {count}");
        }
    }
}
