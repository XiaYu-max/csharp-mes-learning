using System;
using System.Collections.Generic;

namespace Examples
{
    public static class Example2
    {
        public static void Run()
        {
            Console.WriteLine("─── 練習 2：工單編號產生器 ───");
            var date = DateTime.Now.ToString("yyyyMMdd");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"WO-{date}-{i:D3}");
            }
        }
    }
}
