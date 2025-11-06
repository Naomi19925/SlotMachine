

namespace SlotMachine
{
    internal class Program
    {
        static void Main(string[] args)
        {

            {
                Console.Clear();
                Console.WriteLine(@"
                                ######  #       ########  #########  ########
                               #     #  #       #       #     #     #         #
                               #        #       #       #     #     #
                                ######  #       #       #     #      ########
                                      # #       #       #     #               #
                               #      # #       #       #     #     #         #
                                ######  ####### ########      #      #########
                                 
");
                Console.WriteLine(@"Met hoeveel credits wil je spelen");
                Console.WriteLine(@"Credits: tweehonderd");
                Console.WriteLine(@"Credits: ");
                Console.WriteLine(@"Credits: 200.00");

                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine(@"Round 1, place your bets!");
                Console.ResetColor ();
                string input = Console.ReadLine();

                Canplacebet();


            }
        }

        public static void Canplacebet()
        {
            Console.WriteLine("CanPlaceBet");
        }
    }
}