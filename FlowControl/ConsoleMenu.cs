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
                    0: Exit.
                    """);

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Console.WriteLine("Input your age: ");
                        int age = int.Parse(Console.ReadLine());
                        Console.WriteLine($"Your ticket price is {TicketPrice.GetPrice(age)}kr");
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