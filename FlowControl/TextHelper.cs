namespace FlowControl
{
    internal class TextHelper
    {
        internal static void RepeatWordTenTimes()
        {
            Console.WriteLine("Input a word");
            string input = Console.ReadLine();
            string word = input.Trim().Split(' ')[0];

            for (int i = 0; i < 10; i++)
            {
                Console.Write($"{i+1}. {word} ");
            }
            Console.WriteLine();
        }
    }
}