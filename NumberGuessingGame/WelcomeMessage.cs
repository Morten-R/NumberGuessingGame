using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberGuessingGame
{
    public static class WelcomeMessage
    {
        public static string Message()
        {
            return "\nWelcome to the Number Guessing Game!\n" +
                   "I'm thinking of a number between 1 and 100.\n" +
                   "You have 5 chances to guess the correct number. (Depends on the difficulty)\n" +
                   "\n" +
                   "Please select what you want to do:\n" +
                   "1. Easy (10 chances)\n" +
                   "2. Medium (5 chances)\n" +
                   "3. Hard (3 chances)\n" +
                   "4. Show leaderboard.\n";
        }
    }
}
