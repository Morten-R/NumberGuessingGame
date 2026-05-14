using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberGuessingGame
{
    public class MultipleRounds
    {
        public bool PlayAgain()
        {
            UserInput answer = new();

            while (true)
            {
                string validAnswer = answer.GetValidAnswer("\nDo you want to play again? Enter \"yes\" if you want to, or \"no\" if you don't.");

                if (validAnswer.Equals("yes", StringComparison.OrdinalIgnoreCase))
                    return true;

                else if (validAnswer.Equals("no", StringComparison.OrdinalIgnoreCase))
                    return false;

            }
        }
    }
}
