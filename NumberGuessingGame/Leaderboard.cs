using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberGuessingGame
{
    public class Leaderboard
    {
        private List<Score> scores = new List<Score>();

        public void AddScore(Score score)
        {
            scores.Add(score);
        }

        public void ShowScores()
        {
            Console.WriteLine("\n--- Leaderboard ---");

            var sorted = scores
                .OrderByDescending(score => score.Difficulty)
                .ThenBy(score => score.Attempts)
                .ThenBy(score => score.TimeSeconds);

            foreach (var score in sorted)
            {
                Console.WriteLine($"Attempts: {score.Attempts} \t| Time: {score.TimeSeconds:F2}s \t| Difficulty: {score.Difficulty}");
            }
        }
    }
}
