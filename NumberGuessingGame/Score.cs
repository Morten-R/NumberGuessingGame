using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberGuessingGame
{
    public class Score
    {
        public int Attempts { get; set; }
        public double TimeSeconds { get; set; }
        public Difficulty Difficulty { get; set; }
    }
}
