namespace Task_hw
{
    internal class Program
    {
        static async Task Main(string[] args)
        {

            //--1-----------------

            Task t1 = new Task(() => {
                Console.WriteLine("t1 running...");
                Thread.Sleep(1000);
                DateTime dt = DateTime.Now;
                Console.WriteLine($"t1: {dt}");
            });


            Task t2 = Task.Run(() => {
                Console.WriteLine("t2 running...");
                Thread.Sleep(1000);
                DateTime dt = DateTime.Now;
                Console.WriteLine($"t2: {dt}");
            });

            Task t3 = Task.Factory.StartNew(() => {
                Console.WriteLine("t3 running...");
                Thread.Sleep(1000);
                DateTime dt = DateTime.Now;
                Console.WriteLine($"t3: {dt}");
            });

            t1.Start();
            Task.WaitAll(t1, t2, t3);

            //--2-----and----3--------

           
            Console.WriteLine($"count {await increment()}");

            //--4-------------------

            List<int> arr = new List<int> {1,333,2,21,344,56676,334,2332,1,1,3234,343,23,2,5,7778,65,3,2,456,8,99955,3333,223,45,5556,666,678,5,4333,321 };

            Task t5 = Task.Run(() => {
                Console.WriteLine("t5 running...");
                Console.WriteLine($"t5 min: {arr.Min()}");
                Console.WriteLine($"t5 max: {arr.Max()}");
                int sum = 0;
                for (int i = 0; i < arr.Count; i++) { 
                    sum += arr[i];
                }
                Console.WriteLine($"t5 sum: {sum}");
                Console.WriteLine($"t5 average: {sum/arr.Count}");

            });

            t5.Wait();

        }

        public static async Task<int> increment()
        {
            Console.WriteLine("t4 running...");
            Console.Write("min: ");
            int min = int.Parse(Console.ReadLine());
            Console.Write("max: ");
            int max = int.Parse(Console.ReadLine());

            Console.WriteLine($"t4:");
            int count = 0;
            for (int i = min; i <= max; i++)
            {
                Console.WriteLine(i + " ");
                Thread.Sleep(3);
                count++;
                
            }
            return count;
        }
    }
}
