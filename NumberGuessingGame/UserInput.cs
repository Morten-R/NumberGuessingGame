using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberGuessingGame
{
    public class UserInput
    {
        public int GetIntOption(string message)
        {
            Console.WriteLine(message);

            while (true)
            {
                if (Validator.ValidateNumber(Console.ReadLine(), 1, 4, out int result))
                    return result;

                Console.WriteLine("\nPlease enter a number 1 - 4:");
            }
        }

        public int GetIntGuess(string message)
        {
            Console.WriteLine(message);

            while (true)
            {
                if (Validator.ValidateNumber(Console.ReadLine(), 1, 100, out int result))
                    return result;

                Console.WriteLine("\nPlease enter a number 1 - 100:");
            }
        }

        public string GetValidAnswer(string message)
        {
            Console.WriteLine(message);
            string? answer = Console.ReadLine();

            return answer;
        }
    }
}
