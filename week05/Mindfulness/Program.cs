
using System;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        /*
         * Creativity and Exceeding Requirements:
         *
         * 1. Added input validation for activity duration.
         *
         * 2. Listing Activity stores the actual responses entered
         *    by the user and counts them.
         *
         * 3. Added reusable spinner and countdown animations.
         *
         * 4. Reflection and Listing activities randomly select prompts.
         *
         * 5. Reflection activity randomly selects questions.
         *
         * 6. Activities use DateTime to manage their durations.
         */

        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflection activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");

            Console.WriteLine();
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    BreathingActivity breathing = new BreathingActivity();
                    breathing.Run();
                    break;

                case "2":
                    ReflectingActivity reflecting = new ReflectingActivity();
                    reflecting.Run();
                    break;

                case "3":
                    ListingActivity listing = new ListingActivity();
                    listing.Run();
                    break;

                case "4":
                    running = false;
                    Console.WriteLine();
                    Console.WriteLine("Thank you for using the Mindfulness Program!");
                    break;

                default:
                    Console.WriteLine();
                    Console.WriteLine("Invalid option. Please try again.");
                    Thread.Sleep(1500);
                    break;
            }

            if (running && (choice == "1" || choice == "2" || choice == "3"))
            {
                Console.WriteLine();
                Console.WriteLine("Press Enter to return to the menu.");
                Console.ReadLine();
            }
        }
    }
}
