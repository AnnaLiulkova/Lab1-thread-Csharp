using System;
using System.Threading;

namespace Lab1_thread_C_
{
    public class BreakThread
    {
        private readonly bool[] canBreak;
        private readonly long[] stopTimes;

        public BreakThread(int threadsCount)
        {
            this.canBreak = new bool[threadsCount];
            this.stopTimes = new long[threadsCount];

            Console.WriteLine("Generated time for threads:");
            long startTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            Random random = new Random();

            for (int i = 0; i < threadsCount; i++)
            {
                long delaySeconds = random.Next(2, 7);
                this.stopTimes[i] = startTime + (delaySeconds * 1000);

                Console.WriteLine($"{i + 1} thread - {delaySeconds} seconds");
            }
            Console.WriteLine("---");
        }

        public void Run()
        {
            int stoppedCount = 0;

            while (stoppedCount < canBreak.Length)
            {
                long currentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

                for (int i = 0; i < canBreak.Length; i++)
                {
                    if (!canBreak[i] && currentTime >= stopTimes[i])
                    {
                        canBreak[i] = true;
                        stoppedCount++;
                    }
                }

                try
                {
                    Thread.Sleep(1);
                }
                catch (ThreadInterruptedException e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }

        public bool IsCanBreak(int id)
        {
            return canBreak[id];
        }
    }
}