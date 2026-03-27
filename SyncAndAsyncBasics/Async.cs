using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyncAndAsyncBasics
{
    internal class Async
    {
        static void Main(string[] args)
        {

            //Console.WriteLine("aSync method call");
            //var result2 = MyMethodAsync(5);
            //Console.WriteLine($"async method call result : {result2.Result}");


            //Console.WriteLine("Sync method call");
            //var result1 = MyMethod(5);
            //Console.WriteLine($"sync method call result : {result1}");



            //Console.WriteLine("aSync method call");
            //var result2 = MyMethodAsync(5);



            //Console.WriteLine("Sync method call");
            //var result1 = MyMethod(5);

            //Console.WriteLine($"sync method call result : {result1}");
            //Console.WriteLine($"async method call result : {result2.Result}");





            Console.WriteLine("Sync method call");
            var result1 = MyMethod(5);
            Console.WriteLine($"sync method call result : {result1}");


            Console.WriteLine("aSync method call");
            var result2 = MyMethodAsync(5);
            Console.WriteLine($"async method call result : {result2.Result}");

        }

        private static int MyMethod(int Count)
        {
            int result = 0;
            for (int i = 0; i <= Count; i++)
            {
                Thread.Sleep(200);
                Console.WriteLine($"sync number print :{i}");
                result += i;
            }
            return result;
        }


        private static Task<int> MyMethodAsync(int Count)
        {
            Task<int> task = new Task<int>(() =>
            {
                int result = 0;
                for (int i = 0; i <= Count; i++)
                {
                    Thread.Sleep(2000);

                    Console.WriteLine($"async number print :{i}");
                    result += i;
                }
                return result;
            });
            task.Start();
            return task;
        }

        //private static async Task<int> MyMethodAsync(int Count)
        //{
        //    int result = 0;

        //    for (int i = 0; i <= Count; i++)
        //    {
        //        await Task.Delay(2000); // non-blocking
        //        Console.WriteLine($"async number print :{i}");
        //        result += i;
        //    }

        //    return result;
    }
    
}
