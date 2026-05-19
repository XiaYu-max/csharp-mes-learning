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