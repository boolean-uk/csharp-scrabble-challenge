

using csharp_scrabble_challenge.Main;
using System;

Console.WriteLine("Welcome to Scrabble!");


while (true)
{   
    Console.WriteLine("Write a word, or quit with qqq");
    string input = Console.ReadLine();
    Scrabble scrabble = new Scrabble(input);

    if (input == "qqq") break;
    Console.WriteLine($"{input} has score {scrabble.score()}");
   
}
