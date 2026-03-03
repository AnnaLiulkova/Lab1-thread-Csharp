using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1_thread_C_
{
    public class BreakThread
    {
        private readonly bool[] canBreak;
        private readonly Random random;

        public BreakThread(int threadsCount)
        {
            canBreak = new bool[threadsCount];
            random = new Random();
        }

        public void Run()
        {
            for (int i = 0; i < canBreak.Length; i++)
            {
                try
                {
                    int delay = random.Next(2000, 4001);
                    Thread.Sleep(delay);
                }
                catch (ThreadInterruptedException e)
                {
                    Console.WriteLine(e.Message);
                }

                canBreak[i] = true;

            }
        }

        public bool IsCanBreak(int id)
        {
            lock (canBreak)
            {
                return canBreak[id];
            }
        }
    }
}
