using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberGuessingGame
{
    public class Game
    {
        public int NumberOfGuesses { get; private set; }
        public int Attempt { get; private set; }
        public Difficulty DifficultyName { get; private set; }


        private Leaderboard leaderboard = new Leaderboard();


        public void Run()
        {
            bool playAgain = true;

            while (playAgain)
            {
                Attempt = 0; // resets attempts if more rounds are played

                StartGame();

                Menu menu = new Menu();
                int option = menu.GetOption();

                DifficultyName = (Difficulty)option;

                int randomNumber = Random.Shared.Next(1, 101);

                NumberOfGuesses = GetGuessesFromDifficulty(DifficultyName);

                if (option == 1 || option == 2 || option == 3)
                    PlayRound(randomNumber);

                else
                    leaderboard.ShowScores();

                playAgain = new MultipleRounds().PlayAgain();
            }
        }

        public void StartGame()
        {
            Console.WriteLine(WelcomeMessage.Message());
        }

        private void PlayRound(int randomNumber)
        {
            Guessing guessing = new();
            Stopwatch timer = new();

            timer.Start();

            while (NumberOfGuesses > 0)
            {
                int guess = guessing.GetGuess();
                Attempt++;

                if (guess == randomNumber)
                {
                    timer.Stop();
                    TimeSpan ts = timer.Elapsed;
                    string elapsedTime = String.Format("{0:00},{1:00}", ts.Seconds, ts.Milliseconds / 10);

                    Console.WriteLine($"\nCongratulations! You have guessed the correct number! ({guess}) in {Attempt} attempts. (You used {elapsedTime} seconds)");
                    NumberOfGuesses = -1;

                    leaderboard.AddScore(new Score
                    {
                        Attempts = Attempt,
                        TimeSeconds = ts.TotalSeconds,
                        Difficulty = DifficultyName
                    });

                    break;
                }

                else if (guess > randomNumber)
                    Console.WriteLine($"\nIncorrect! The number is lower than {guess}.");
                else
                    Console.WriteLine($"\nIncorrect! The number is higher than {guess}.");

                NumberOfGuesses--;
                Console.WriteLine($"You have {NumberOfGuesses} guesses left!");
            }

            if (NumberOfGuesses == 0)
            {
                timer.Stop();
                Console.WriteLine($"\nSorry, you ran out of chances to guess. Try again! (The number was {randomNumber})");
            }
        }

        public int GetGuessesFromDifficulty(Difficulty difficulty)
        {
            return difficulty switch
            {
                Difficulty.Easy => 10,
                Difficulty.Medium => 5,
                Difficulty.Hard => 3,
                _ => 0
            };
        }
    }
}
