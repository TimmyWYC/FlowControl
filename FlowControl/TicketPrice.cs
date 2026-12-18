namespace FlowControl
{
    public class TicketPrice
    {
        public static int GetPrice()
        {
            Console.WriteLine("Input your age: ");
            int age = int.Parse(Console.ReadLine() ?? "");

            if (age < 20) return 80;
            if (age > 64) return 90;
            return 120;
        }

        public static int GetGroupPrice()
        {
            int groupSize = 0;
            int sum = 0;
            Console.WriteLine("Input total number of people: ");
            groupSize = int.Parse(Console.ReadLine() ?? "");
            for (int i = 0; i < groupSize; i++)
            {
                sum += GetPrice();
            }
            Console.WriteLine($"Total number of people: {groupSize}");
            return sum;
        }

    }
}