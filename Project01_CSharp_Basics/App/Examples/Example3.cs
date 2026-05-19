using System;

namespace Examples
{
    public static class Example3
    {
        static double CalculateRate(int completed, int planned)
        {
            if (planned == 0) return 0;
            return (double)completed / planned * 100;
        }

        public static void Run()
        {
            Console.WriteLine("─── 練習 3：完工率計算機 ───");
            var data = new (string id, int completed, int planned)[]
            {
                ("WO-001", 100, 100),
                ("WO-002", 75, 100),
                ("WO-003", 0, 80),
                ("WO-004", 50, 50),
                ("WO-005", 30, 200),
            };

            foreach (var item in data)
            {
                double rate = CalculateRate(item.completed, item.planned);
                Console.WriteLine($"{item.id} 完工率：{rate:F1}%");
            }
        }
    }
}
