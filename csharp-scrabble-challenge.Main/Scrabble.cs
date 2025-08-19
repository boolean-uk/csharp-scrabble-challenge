namespace csharp_scrabble_challenge.Main;

public class Scrabble
{
    private static readonly Dictionary<char, int> _characterScores = new()
    {
        { 'a', 1 }, { 'e', 1 }, { 'i', 1 }, { 'o', 1 }, { 'u', 1 },
        { 'l', 1 }, { 'n', 1 }, { 'r', 1 }, { 's', 1 }, { 't', 1 },

        { 'd', 2 }, { 'g', 2 },

        { 'b', 3 }, { 'c', 3 }, { 'm', 3 }, { 'p', 3 },

        { 'f', 4 }, { 'h', 4 }, { 'v', 4 }, { 'w', 4 }, { 'y', 4 },

        { 'k', 5 },

        { 'j', 8 }, { 'x', 8 },

        { 'q', 10 }, { 'z', 10 },
    };

    private static readonly CharacterMultiplier[] _multipliers =
    [
        new() { CloseIndicator = '}', OpenIndicator = '{', Multiplier = 2, },
        new() { CloseIndicator = ']', OpenIndicator = '[', Multiplier = 3, },
    ];

    private readonly string _inputWord;
    private const int DEFAULT_MULTIPLIER = 1;

    public Scrabble(string word)
    {
        _inputWord = word;
    }

    public int score()
    {
        int score = 0;
        string lowerWord = _inputWord.ToLower();
        char[] chars = lowerWord.ToCharArray();

        int currentMultiplier = DEFAULT_MULTIPLIER;
        
        foreach (char c in chars)
        {
            foreach (var characterMultiplier in _multipliers)
            {
                if (c == characterMultiplier.OpenIndicator)
                {
                    currentMultiplier = characterMultiplier.Multiplier;
                }
                else if (c == characterMultiplier.CloseIndicator)
                {
                    currentMultiplier = DEFAULT_MULTIPLIER;
                }
            }
            
            if (_characterScores.TryGetValue(c, out int cScore))
            {
                score += cScore * currentMultiplier;
            }
        }

        return score;
    }
}