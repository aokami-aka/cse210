using System;

class Program
{
    static void Main(string[] args)
    {
        // Creative additions:
        // 1. The program hides three random words per round, instead of hiding only one word.
        // 2. Previously hidden words are excluded from the random selection, preventing repeated selections.
        // 3. Punctuation remains visible when words are hidden.

        Reference reference = new Reference("Proverbs", 3, 5, 6);

        string text = "Trust in the Lord with all your heart and lean not on your own understanding. " +
                      "In all your ways submit to him and he will make your paths straight.";

        Scripture scripture = new Scripture(reference, text);

        while (true)
        {
            Console.Clear();

            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();

            if (scripture.IsCompletelyHidden())
            {
                Console.WriteLine("Congratulations! All words are hidden.");
                break;
            }

            Console.WriteLine("Press ENTER to hide more words or type 'quit' to exit.");

            string input = Console.ReadLine();

            if (input != null && input.Trim().ToLower() == "quit")
            {
                break;
            }

            scripture.HideRandomWords(3);
        }
    }
}