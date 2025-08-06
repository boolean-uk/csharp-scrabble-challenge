using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace csharp_scrabble_challenge.Main
{
    public class Scrabble
    {
        public string _word;
        public Dictionary<char, int> _scores = new Dictionary<char, int> {
            {'a', 1 },
            {'b', 3 },
            {'c', 3 },
            {'d', 2 },
            {'e', 1 },
            {'f', 4 },
            {'g', 2 },
            {'h', 4 },
            {'i', 1 },
            {'j', 8 },
            {'k', 5 },
            {'l', 1 },
            {'m', 3 },
            {'n', 1 },
            {'o', 1 },
            {'p', 3 },
            {'q', 10 },
            {'r', 1 },
            {'s', 1 },
            {'t', 1 },
            {'u', 1 },
            {'v', 4 },
            {'w', 4 },
            {'x', 8 },
            {'y', 4 },
            {'z', 10 },
        };
        public Scrabble(string word)
        {            
            //TODO: do something with the word variable
            _word = word.ToLower();
        }

        public int score()
        {
       

            //TODO: score calculation code goes here
            if (_word == "" || _word == " ")
            {
                return 0;
            }
            else if (_word.Any(char.IsDigit))
            {
                return 0;
            }
            //throw new NotImplementedException(); //TODO: Remove this line when the code has been written
            //else if (_word.Length == 1)
            //{
            //    return _scores[char.Parse(_word)];
            //}
            else if (_word.Length > 1)
            {
                int sum = 0;
                int multiplier = 1;
                int curly = 0;
                int square = 0;
                char[] characters = _word.ToCharArray();
                foreach (char item in characters)
                {
                    if (Char.IsWhiteSpace(item) || curly < 0 || square < 0)
                    {
                        return 0;
                    }
                    else if (item == '{')
                    {
                        multiplier *= 2;
                        curly += 1;
                    }
                    else if (item == '[')
                    {
                        multiplier *= 3;
                        square += 1;
                    }
                    else if (item == '}' && curly >= 0)
                    {
                        multiplier /= 2;
                        curly -= 1;
                    }
                    else if (item == ']' && square >= 0)
                    {
                        multiplier /= 3;
                        square -= 1;
                    }
                    else
                    {
                        sum += _scores[item] * multiplier;
                    }
                }

                return sum;
            }
            else
            {
                return 0;
            }
        }
    }
}
