namespace FlowControl
{
    public class TicketPrice
    {
        public static int GetPrice()
        {
            int age = 0;
            bool isValid = false;
            do
            {
                Console.WriteLine("Input your age: ");
                // try to parse input and if the string is a int and not negative then leave the loop
                isValid = int.TryParse(Console.ReadLine(), out age);
            }
            while (!isValid || age < 0);

            if (age < 5 || age > 100) return 0;
            if (age < 20) return 80;
            if (age < 20) return 80;
            if (age > 64) return 90;
            return 120;
        }

        public static int GetGroupPrice()
        {
            int groupSize = 0;
            int sum = 0;
            bool isValid = false;
            do
            {
                Console.WriteLine("Input total number of people: ");
                // try to parse input and if the string is a int and the groupSize is at least 2 people then leave the loop
                isValid = int.TryParse(Console.ReadLine(), out groupSize);
            }
            while (!isValid || groupSize < 2);
            for (int i = 0; i < groupSize; i++)
            {
                sum += GetPrice();
            }
            Console.WriteLine($"Total number of people: {groupSize}");
            return sum;
        }

    }
}