using TheWorld.GameMechanics;
using TheWorld.GameMechanics.Items;

namespace TheWorld.Engine;

/// <summary>
/// The old way of writing a command:  one static method per command, matched by its word.
/// Go and Look moved into Command.cs, as types of their own.  Take and Use are still here, and they'll be
/// ported to the same style.
///
/// Every one of them takes the GameData and the command's parameters, and hands back the text to show
/// the player.  None of them prints anything:  Program.cs does the printing.  That's Lesson 3's split,
/// between knowing what happened and showing it.
///
/// TODO:  Results, Step 6 (Lesson 9):  Every command hands back a string, whether it worked or not.
/// "Go where?" and "You can't get to cave from here." come back exactly like a successful look, so
/// GameState can't tell them apart, and neither can Program.cs, which prints whatever string it's handed.
/// Change each command's Execute (in Command.cs) to return Result&lt;string&gt;.  "Go where?" is a ValidationFailure:
/// the player typed something incomplete.  Which of the other failures are ValidationFailures, and which are ErrorResults?
/// "attack" lives in GameState.cs, not in a command, but it's a command too, with failures of its own.
/// Then decide where each case gets shown:  Console.Warn for a failure, plain text for a success, or whatever
/// you think fits.  Right now GameState.Next hands Program.cs a plain string.  Should it hand over the Result
/// instead?  The commands still don't print anything.  That's still Lesson 3's split.
/// </summary>
[Obsolete("Go and Look are command types now (see Command.cs).  Take and Use are waiting to be ported.")]
public static class Commands
{
    // TODO:  Results, Step 3c (Lesson 9, Meeting 3):  Take and Use were written before Get handed back a Result.
    // Give Take Look's shape first:  Take opens the Result, and a TakeFrom does the work with a real Area.
    // Then fix what's left with the SMALLEST change that builds.  Touch only the lines the compiler points at.
    // Use is Take again, word for word.  Does it need fixing twice?
    // Then add "take" to Exploration in GameState.cs, the way "look" is there, and play:  take lantern,
    // take statue, take banana.  Is every answer right?  If one isn't, find the line that should have caught it,
    // and work out why the compiler never said a word about it.
    public static string Take(GameData gameData, IReadOnlyList<string> parameters)
    {
        var area = gameData.Get(gameData.CurrentArea);
        if (area is null)
            return "You are nowhere at all.  (CurrentArea was never set.)";

        if (parameters.Count == 0)
            return area.LookAround();

        // Item names can have spaces in them, like "health potion", so every parameter is part of the name.
        var name = string.Join(' ', parameters);
        var label = area.Items.FirstOrDefault(l => l.Label.Equals(name, StringComparison.OrdinalIgnoreCase));
        
        var item = gameData.Get(label);

        if (item is ICarryable)
            return $"You take the {item.Name}.";

        else if (item is null)
            return $"You don't see any {name} here.";

        else
            return "Nice try, you cant take this item. ";

    }
    //TODO:THIS IS UNFINISHED
    
    //^^^^^^^^^^^^^^^
    //^^^^^^
    //^^^^^
    //^^^^^
    public static string Use(GameData gameData, IReadOnlyList<string> parameters)
    {
        var area = gameData.Get(gameData.CurrentArea);
        if (area is null)
            return "You are nowhere at all.  (CurrentArea was never set.)";

        if (parameters.Count == 0)
            return area.LookAround();

        // Item names can have spaces in them, like "health potion", so every parameter is part of the name.
        var name = string.Join(' ', parameters);
        var label = area.Items.FirstOrDefault(l => l.Label.Equals(name, StringComparison.OrdinalIgnoreCase));
        
        var item = gameData.Get(label);

        if (item is ICarryable)
            return $"You take the {item.Name}.";

        else if (item is null)
            return $"You don't see any {name} here.";

        else
            return "Nice try, you cant take this item. ";

    }
}
