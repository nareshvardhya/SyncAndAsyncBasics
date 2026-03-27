using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyncAndAsyncBasics
{
    internal class AsyncAndAwait
    {
        //static void Main(string[] args)
        //{
        //    Console.WriteLine("Main method started");
        //    Method1();
        //    Console.WriteLine("Main method ended");
        //}
        //public static void Method1()
        //{
        //    Console.WriteLine("Method1 started");
        //    Thread.Sleep(5000);
        //    Console.WriteLine("\n");
        //    Console.WriteLine("Method1 ended");
        //}


        static void Main(string[] args)
        {
            Console.WriteLine("Main method started");
            Method1();
            Console.WriteLine("Main method ended");
        }
        public async static void Method1()
        {
            Console.WriteLine("Method1 started");
            //Thread.Sleep(5000);
            await Task.Delay(2000);
            //Console.WriteLine("\n");
            Console.WriteLine("Method1 ended");
        }
    }
}
