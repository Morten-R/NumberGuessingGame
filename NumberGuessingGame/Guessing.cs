using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberGuessingGame
{
    public class Guessing
    {
        public int GetGuess()
        {
            UserInput input = new();

            int guess = input.GetIntGuess("Please enter your guess:");

            return guess;
        }
    }
}
