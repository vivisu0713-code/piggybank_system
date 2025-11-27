using System;
using System.Threading; // 用於模擬延遲，增加互動感

public class PiggyBank
{
    // 使用 long 來儲存餘額，以防未來金額變大
    private static decimal balance = 0;
    private static decimal goal = 500; // 預設儲蓄目標
    private static string goalName = "一個超酷的玩具！"; // 預設目標名稱
    
    // 儲存路徑，用於顯示給用戶
    private const string privateDataPath = "/artifacts/__app_id/users/__userId/piggybank_data";

    public static void Main(string[] args)
    {
        // 設定主控台字體顏色
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        
        // 歡迎訊息
        DisplayHeader();
        
        // 模擬從 Firestore 加載數據（由於這裡是單一檔案範例，我們假設數據已加載）
        Console.WriteLine($"✨ 歡迎回來，小主人！你的儲蓄數據保存在這裡：\n{privateDataPath}");
        Console.WriteLine($"🎉 現在就開始管理你的「夢想撲滿」吧！");
        Thread.Sleep(1000); // 增加一點延遲

        while (true)
        {
            ShowMenu();
            string choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    DepositMoney();
                    break;
                case "2":
                    WithdrawMoney();
                    break;
                case "3":
                    ShowStatus();
                    break;
                case "4":
                    SetGoal();
                    break;
                case "5":
                    ExitProgram();
                    return; // 退出迴圈和程式
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("⚠️ 哎呀！請輸入 1 到 5 之間的數字。");
                    Console.ResetColor();
                    break;
            }
            Console.WriteLine("\n----------------------------------------\n");
            Thread.Sleep(500);
        }
    }

    // 顯示歡迎標題
    private static void DisplayHeader()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("╔═══════════════════════════════════════╗");
        Console.WriteLine("║        💰 夢想小豬撲滿系統 🐷         ║");
        Console.WriteLine("║        （專屬小主人的儲蓄幫手）       ║");
        Console.WriteLine("╚═══════════════════════════════════════╝");
        Console.ResetColor();
    }

    // 顯示菜單選項
    private static void ShowMenu()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("🌈 你想做什麼呢？");
        Console.WriteLine("1. 存入金幣 ➕ (Deposit)");
        Console.WriteLine("2. 取出金幣 ➖ (Withdraw)");
        Console.WriteLine("3. 查看撲滿狀況 💡 (Status)");
        Console.WriteLine("4. 設定夢想目標 🌟 (Set Goal)");
        Console.WriteLine("5. 掰掰！👋 (Exit)");
        Console.Write("請輸入你的選擇 (1-5): ");
        Console.ResetColor();
    }

    // 處理存款
    private static void DepositMoney()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("🎁 你這次想要存入多少金幣呢？(請輸入數字): ");
        Console.ResetColor();
        
        if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
        {
            balance += amount;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"🎉 成功！你存入了 {amount:N0} 金幣。撲滿重了一點！");
            Console.WriteLine($"💰 現在撲滿裡總共有 {balance:N0} 金幣！");
            CheckGoalProgress();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ 無效的輸入。請輸入一個正數！");
            Console.ResetColor();
        }
    }

    // 處理提款
    private static void WithdrawMoney()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write("🤔 你想取出多少金幣去買東西呢？(請輸入數字): ");
        Console.ResetColor();
        
        if (decimal.TryParse(Console.ReadLine(), out decimal amount) && amount > 0)
        {
            if (amount <= balance)
            {
                balance -= amount;
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"💸 成功取出 {amount:N0} 金幣。希望你買到喜歡的東西！");
                Console.WriteLine($"💰 撲滿裡還剩下 {balance:N0} 金幣。");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("🛑 餘額不足！撲滿裡的金幣不夠支付這麼多喔。");
                Console.WriteLine($"你的撲滿裡只有 {balance:N0} 金幣。");
            }
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ 無效的輸入。請輸入一個正數！");
            Console.ResetColor();
        }
    }

    // 顯示目前狀態
    private static void ShowStatus()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n--- 🌟 你的撲滿報告 🌟 ---");
        Console.WriteLine($"當前金幣總數: 💰 {balance:N0} 金幣");
        
        if (goal > 0)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"你的夢想目標是: {goalName} (需要 {goal:N0} 金幣)");
            
            if (balance >= goal)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("🎉 恭喜你！你已經達成目標了！快去實現夢想吧！");
            }
            else
            {
                decimal needed = goal - balance;
                decimal progress = (balance / goal) * 100;
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"還差 {needed:N0} 金幣就能買到 {goalName} 囉！加油！");
                Console.WriteLine($"進度: {progress:F2}% (用 {DrawProgressBar(progress)} 表示)");
            }
        }
        else
        {
            Console.WriteLine("你還沒有設定目標呢！快用選項 4 設定一個吧！");
        }
        Console.WriteLine("-----------------------------");
        Console.ResetColor();
    }
    
    // 檢查是否達成目標
    private static void CheckGoalProgress()
    {
        if (goal > 0 && balance >= goal)
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("\n✨✨✨ 目標達成警報！✨✨✨");
            Console.WriteLine($"恭喜！你已經存夠了 {goal:N0} 金幣來買 {goalName}！太棒了！");
            Console.WriteLine("✨✨✨✨✨✨✨✨✨✨✨✨");
            Console.ResetColor();
        }
    }

    // 設定新的儲蓄目標
    private static void SetGoal()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("⭐ 你的夢想是什麼？(例如: 超級機器人): ");
        string newGoalName = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(newGoalName))
        {
            goalName = newGoalName;
        }

        Console.Write($"🎯 {goalName} 需要多少金幣呢？(請輸入數字): ");
        
        if (decimal.TryParse(Console.ReadLine(), out decimal newGoal) && newGoal > 0)
        {
            goal = newGoal;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"✅ 目標已設定！讓我們一起為 {goalName} (目標 {goal:N0} 金幣) 努力存錢吧！");
            CheckGoalProgress();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ 目標金額無效。請輸入一個正數。目標保持不變。");
        }
        Console.ResetColor();
    }
    
    // 繪製進度條 (簡單的文字模擬)
    private static string DrawProgressBar(decimal progress)
    {
        int barLength = 20;
        int filled = (int)Math.Round(progress / 100 * barLength);
        filled = Math.Min(filled, barLength); // 確保不會超過長度
        
        string filledBar = new string('█', filled);
        string emptyBar = new string('░', barLength - filled);
        
        return $"[{filledBar}{emptyBar}]";
    }

    // 退出程式
    private static void ExitProgram()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("👋 謝謝你使用夢想撲滿！別忘了明天繼續存錢喔！掰掰！");
        Console.ResetColor();
        Thread.Sleep(1500);
    }
}
