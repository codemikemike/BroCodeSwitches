namespace BroCodeSwitches
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Switch = an efficient alternative to if/else statements

            Console.WriteLine("What day is it today?");
            string day = Console.ReadLine().ToLower();

            // Switch statement
            switch (day)
            {
                case "monday":
                    Console.WriteLine("It's Monday, back to work!");
                    break;
                case "tuesday":
                    Console.WriteLine("It's Tuesday, keep going!");
                    break;
                case "wednesday":
                    Console.WriteLine("It's Wednesday, we're halfway there!");
                    break;
                case "thursday":
                    Console.WriteLine("It's Thursday, almost the weekend!");
                    break;
                case "friday":
                    Console.WriteLine("It's Friday, the weekend is near!");
                    break;
                case "saturday":
                    Console.WriteLine("It's Saturday, enjoy your day off!");
                    break;
                case "sunday":
                    Console.WriteLine("It's Sunday, rest up for the week ahead!");
                    break;
                default:
                    Console.WriteLine("That's not a valid day of the week.");
                    break;
            }

            // Optional: Pause console
            Console.ReadKey();
        } // <--- This closing brace was missing!
    }
}