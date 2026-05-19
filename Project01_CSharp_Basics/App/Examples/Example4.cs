using System;

namespace Examples
{
    public static class Example4
    {
        public static void Run()
        {
            Console.WriteLine("─── 練習 4：設備清單掃描 ───");
            string[] machines = { "CNC-01", "CNC-02", "SMT-01", "AOI-01", "PACK-01" };
            int i = 1;
            foreach (string m in machines)
            {
                Console.WriteLine($"  {i}. {m}");
                i++;
            }
        }
    }
}
