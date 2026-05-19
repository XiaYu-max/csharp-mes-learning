// ── 整數（int）：用於數量
int quantity = 100;

// ── 小數（double）：一般浮點計算
double weight = 1.75;

// ── 高精度小數（decimal）：金額務必用這個！
decimal price = 1250.50m;   // 注意結尾有 m

// ── 文字（string）
string productName = "PCB 主板 A型";

// ── 布林（bool）：true 或 false
bool isActive = true;

// ── 輸出（$ 符號讓你在字串裡嵌入變數）
Console.WriteLine($"產品名稱：{productName}");
Console.WriteLine($"庫存數量：{quantity} 個");
Console.WriteLine($"單  價：{price:C}");     // :C 自動格式化成貨幣
Console.WriteLine($"是否啟用：{isActive}");
Console.WriteLine($"重    量：{weight:F2} kg");  // F2 = 顯示 2 位小數

// --- Examples menu ---
Console.WriteLine();
Console.WriteLine("選擇要執行的範例（1-5），輸入 all 執行全部，或直接按 Enter 結束：");
var choice = Console.ReadLine();
if (!string.IsNullOrWhiteSpace(choice))
{
	switch (choice.Trim().ToLower())
	{
		case "1": Examples.Example1.Run(); break;
		case "2": Examples.Example2.Run(); break;
		case "3": Examples.Example3.Run(); break;
		case "4": Examples.Example4.Run(); break;
		case "5": Examples.Example5.Run(); break;
		case "all":
			Examples.Example1.Run();
			Examples.Example2.Run();
			Examples.Example3.Run();
			Examples.Example4.Run();
			Examples.Example5.Run();
			break;
		default:
			Console.WriteLine("未支援的選項");
			break;
	}
}