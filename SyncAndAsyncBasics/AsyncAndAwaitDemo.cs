using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyncAndAsyncBasics
{
    internal class AsyncAndAwaitDemo
    {

        static void Main()
        {
            CookRice();
            MakeTea();
        }

        static void CookRice()
        {
            Console.WriteLine("Start Rice");
            Thread.Sleep(3000);
            Console.WriteLine("Rice Done");
        }

        static void MakeTea()
        {
            Console.WriteLine("Start Tea");
            Thread.Sleep(2000);
            Console.WriteLine("Tea Done");
        }








        //static async Task Main(string[] args)
        //{
        //    AsyncAndAwaitDemo obj1 = new AsyncAndAwaitDemo();

        //    var foodTask = obj1.MakeFood();
        //    var teaTask = obj1.MakeTea();

        //    await Task.WhenAll(foodTask, teaTask);
        //}

        //public async Task MakeFood()
        //{
        //    Console.WriteLine("preparing food");
        //    await Task.Delay(3000);
        //    Console.WriteLine("food is ready");
        //}
        //public async Task MakeTea()
        //{
        //    Console.WriteLine("Start Tea");
        //    await Task.Delay(2000);
        //    Console.WriteLine("Tea Done");
        //}
    }
}
