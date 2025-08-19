namespace csharp_scrabble_challenge.Main;

internal static class Program
{
    public static void Main(string[] args)
    {
        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("Please type a word:");
            string? word = Console.ReadLine();

            if (word != null)
            {
                if (word == "exit") exit = true;
                else Console.WriteLine($"The score is: {new Scrabble(word).score()}");
            }
        }
    }
}