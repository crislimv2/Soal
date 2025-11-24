namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var counterService = new CounterService();
            Thread t1 = new Thread(() =>
            {
                for (int i = 0; i < 100000; i++)
                {
                    counterService.Increment();
                }
            });
            Thread t2 = new Thread(() =>
            {
                for (int i = 0; i < 100000; i++)
                {
                    counterService.Increment();
                }
            });
            t1.Start();
            t2.Start();

            t1.Join();
            t2.Join();
            Console.WriteLine($"Counter Value: {counterService.GetValue()}");
        }

        // 1. What potential problems could occur if this class is used by multiple threads simultaneously?
        // masalah yang biasanya muncul jika ditambahkannya thread adalah terjadi nya race condition, yang dimana setiap thread
        // ingin mengubah value counter diwaktu yang sama, hal ini dapat terjadi bergantung dengan complexitas code

        // 2. Provide a corrected version that ensures thread-safety without sacrificing too much performance.
        public class CounterService
        {
            private int counter = 0;

            public void Increment()
            {
                Interlocked.Increment(ref counter);
            }

            public void Decrement()
            {
                Interlocked.Decrement(ref counter);
            }

            public int GetValue()
            {
                return counter;
            }
        }

        // 3. Explain how your approach would differ if this counter were implemented in a distributed environment instead of a single process.
        // fungsi Interlocked ini untuk supaya operasi tidak diganggu oleh thread lain.
    }
}
