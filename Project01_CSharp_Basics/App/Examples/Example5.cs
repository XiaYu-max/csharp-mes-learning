using System;
using System.Collections.Generic;

namespace Examples
{
    public static class Example5
    {
        public static void Run()
        {
            Console.WriteLine("─── 練習 5：生產日報 ───");
            var finished = new List<string>
            {
                "WO-2024-001",
                "WO-2024-002",
                "WO-2024-003",
                "WO-2024-004"
            };

            var today = DateTime.Now.ToString("yyyy/MM/dd");
            Console.WriteLine($"=== 今日生產日報（{today}）===");
            Console.WriteLine($"工單總數：{finished.Count}");
            Console.WriteLine("完工清單：");
            for (int i = 0; i < finished.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {finished[i]}");
            }
        }
    }
}
