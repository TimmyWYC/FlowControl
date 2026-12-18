namespace FlowControl
{
    internal class TextHelper
    {
        internal static void RepeatWordTenTimes()
        {
            Console.WriteLine("Input a word");
            string input = Console.ReadLine() ?? "";
            string word = input.Trim().Split(' ')[0];

            for (int i = 0; i < 10; i++)
            {
                Console.Write($"{i+1}. {word} ");
            }
            Console.WriteLine();
        }
        internal static void PrintTheThirdWord()
        {
            while (true)
            {
                Console.WriteLine("Input at least 3 words");
                string input = Console.ReadLine() ?? "";
                string[] splitWords = input.Trim().Split(' ');

                //check if there is at least 3 words in the string input
                if (splitWords.Length >= 3)
                {
                    Console.WriteLine($"{splitWords[2]}");
                    return;
                }

                Console.WriteLine("Wrong input.");
            }
        }

    }
}