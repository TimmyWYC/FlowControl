namespace FlowControl
{
    public class TicketPrice
    {
        public static int GetPrice(int age)
        {
            if (age < 20) return 80;
            if (age > 64) return 90;
            return 120;
        }
    }
}