namespace TheWorld.Engine;

/// <summary>
/// The most basic parser there is:  break the line apart at the spaces, and make the Command the first word names.
/// The first word is the command, and the rest are its parameters.
///
/// It knows which commands have a type of their own, and nothing about what their parameters mean.
/// A word it has no type for becomes an UnknownCommand, and GameState looks at its CommandWord.
/// </summary>
public static class CommandParser
{
    public static Command Parse(string input)
    {
        // RemoveEmptyEntries:  "go    north" is two words, not five.
        // TrimEntries:  stray tabs and spaces come off each word.
        var words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (words.Length == 0)
            return new UnknownCommand(string.Empty, []);

        var word = words[0].ToLowerInvariant();
        var parameters = words[1..];

        // TODO:  Filthy Filthy STRINGS we can do better...
        return word switch
        {
            "look" => new Look(word, parameters),
            "go"   => new Go(word, parameters),
            "take" => new Take(word, parameters),
            //  TODO:  Uncomment when Use is back "use"  => new Use(word, parameters),
            "quit" => new Quit(word, parameters),
            "inventory" => new Inventory(word, parameters),
            _      => new UnknownCommand(word, parameters),
        };
    }
}
