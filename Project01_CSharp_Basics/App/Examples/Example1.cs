using System;
using System.Collections.Generic;

namespace Examples
{
    public static class Example1
    {
        public static void Run()
        {
            Console.WriteLine("─── 練習 1：庫存狀態顯示器 ───");
            var products = new Dictionary<string, int>
            {
                { "PCB-A", 0 },
                { "Fan-60mm", 30 },
                { "PSU-500W", 120 }
            };

            foreach (var kv in products)
            {
                var name = kv.Key;
                var qty = kv.Value;
                if (qty == 0) Console.WriteLine($"{name} 🔴 缺料");
                else if (qty < 50) Console.WriteLine($"{name} 🟡 庫存不足（現有 {qty}）");
                else Console.WriteLine($"{name} 🟢 庫存正常（現有 {qty}）");
            }
        }
    }
}
