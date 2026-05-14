using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberGuessingGame
{
    public class Menu
    {
        public int GetOption()
        {
            UserInput input = new();

            int option = input.GetIntOption("Choose option (1 - 4)");

            switch (option)
            {
                case 1:
                    Console.WriteLine("\nGreat! You chose Easy difficulty (10 guesses)");
                    Console.WriteLine("Let's start the game!");
                    break;

                case 2:
                    Console.WriteLine("\nGreat! You chose Medium difficulty (5 guesses)");
                    Console.WriteLine("Let's start the game!");
                    break;

                case 3:
                    Console.WriteLine("\nGreat! You chose Hard difficulty (3 guesses)");
                    Console.WriteLine("Let's start the game!");
                    break;

                default:
                    break;
            }

            return option;
        }
    }
}
