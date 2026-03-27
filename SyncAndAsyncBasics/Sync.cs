using System;

namespace SyncAndAsyncBasics
{
    class Sync
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sync method call");
            var result1 = MyMethod(5);
            Console.WriteLine($"sync method call result : {result1}");
        }

        private static int MyMethod(int Count)
        {
            int result = 0;
            for (int i=0; i<=Count; i++)
            {
                Thread.Sleep(1000);
                Console.WriteLine($"sync number print :{i}");
                result += i;
            }
            return result;
        }
    }
}
