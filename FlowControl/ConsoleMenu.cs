using System.Security.Cryptography.X509Certificates;

namespace FlowControl
{
    public class ConsoleMenu
    {
        private bool _running = true;
        
        public void Run()
        {
            while (_running)
            {
                Console.WriteLine("""
                    Welcome to the main menu.
                    Enter the number next to an option to continue.
                    1: Check the ticket prices at the local cinema.
                    2: Check the ticket price for an entire group.
                    3: Write a word 10 times.
                    4: Write the third word.
                    0: Exit.
                    """);

                string input = Console.ReadLine() ?? "";

                switch (input)
                {
                    case "1":
                        Console.WriteLine($"Your ticket price is {TicketPrice.GetPrice()}kr");
                        break;
                    case "2":
                        Console.WriteLine($"Your total ticket price is {TicketPrice.GetGroupPrice()}kr");
                        break;
                    case "3":
                        TextHelper.RepeatWordTenTimes();
                        break;
                    case "4":
                        TextHelper.PrintTheThirdWord();
                        break;
                    case "0":
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid input, try again.");
                        break;
                }
            }
        }
    }
}