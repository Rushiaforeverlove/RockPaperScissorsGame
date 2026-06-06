using System.Runtime.InteropServices;

namespace RockPaperScissorsGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {

            
                Console.WriteLine("=== 猜拳遊戲 ===");
                Console.WriteLine("請選擇你的出拳：");
                Console.WriteLine("1. 剪刀");
                Console.WriteLine("2. 石頭");
                Console.WriteLine("3. 布");
                Console.WriteLine("Q. 離開");

                Console.Write("請輸入 1-3：");

                //使用者輸入
                string playerInput = Console.ReadLine()!;

                if(playerInput.ToUpper() == "Q")
                {
                    break;

                }
            


                if (int.TryParse(playerInput, out int playerChoice))
                {
                    if (playerChoice <= 0 || playerChoice >=4)
                    {
                        Console.WriteLine($"輸入錯誤，請輸入1,2,3");
                        continue;

                    }
                    Console.WriteLine($"玩家輸入的是:{GetChoiceName(playerChoice)}");
                }
                else
                {
                    Console.WriteLine("輸入不正確請重新輸入!");
                    continue;
                }
                Random random = new Random();

                int computerChoice = random.Next(1, 4);//1-3
                Console.WriteLine($"電腦選擇的是:{GetChoiceName(computerChoice)}");

                static string GetChoiceName(int choice)
                {
                    if (choice == 1) return "剪刀";
                    if (choice == 2) return "石頭";
                    if (choice == 3) return "布";

                    return "未知";
                }

                Console.WriteLine($"結果是:{GetResult(playerChoice, computerChoice)}");

                Thread.Sleep(1000);
                Console.WriteLine("============================================================");

                static string GetResult(int player , int computer)
                {


                    if (player == computer)
                    {
                        return "平手";
                    }
                    else if((player==1 && computer==3) || (player == 2 && computer == 1) || (player == 3 && computer == 2))
                    {
                        return "你贏了!";
                    }
                    else
                    {
                        return "你輸了!";
                    }
                }
            }
        }
    }
}
