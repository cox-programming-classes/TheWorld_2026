using System.Diagnostics;
using TheWorld.GameMechanics;
using TheWorld.GameMechanics.Items;

namespace TheWorld.Engine;

/// <summary>
/// The old way of writing a command:  one static method per command, matched by its word.
/// Go and Look moved into Command.cs, as types of their own.  Take and Use are still here, and they'll be
/// ported to the same style.
///
/// Every one of them takes the GameData and the command's parameters, and hands back the text to show
/// the player.  They don't print anything:  whoever calls them does.
/// </summary>
[Obsolete("Go and Look are command types now (see Command.cs).  Take and Use are waiting to be ported.")]
public static class Commands
{
    // TODO:  Results, Step 3c (Lesson 9, Meeting 3):  Take and Use were written before Get handed back a Result.
    // Give Take Look's shape first:  Take opens the Result, and a TakeFrom does the work with a real Area.
    // Then fix what's left with the SMALLEST change that builds.  Touch only the lines the compiler points at.
    // Use is Take again, word for word.  Does it need fixing twice?
    // Then add "take" to Exploration in GameState.cs.  The parser has no type for "take", so it makes an
    // UnknownCommand:  put a block above the line that hands UnknownCommand to Execute, and show what Take
    // hands back.  Then play:  take lantern, take statue, take banana.  Is every answer right?  If one isn't,
    // find the line that should have caught it, and work out why the compiler never said a word about it.
    public static string Take(GameData gameData, IReadOnlyList<string> parameters)
    {
        var areaResult = gameData.Get(gameData.CurrentArea);

        // Using if-statements to handle Result<T> union possibilities.
        
        if (areaResult is ErrorResult error)
            return error.ErrorMessage;

        if (areaResult is ValidationFailure validationFailure)
            return string.Join("\n", validationFailure.ErrorMessages);

        if (areaResult is Area area)
        {
            if (parameters.Count == 0)
                return area.LookAround();

            // Item names can have spaces in them, like "health potion", so every parameter is part of the name.
            var name = string.Join(' ', parameters);
            var label = area.Items.FirstOrDefault(l => l.Label.Equals(name, StringComparison.OrdinalIgnoreCase));

            var itemResult = gameData.Get(label);

            if (itemResult is ErrorResult errorI)
                return errorI.ErrorMessage;

            if (itemResult is ValidationFailure validationFailureI)
                return string.Join("\n", validationFailureI.ErrorMessages);

            if (itemResult is Item item)
            {
                if (item is ICarryable)
                    return $"You take the {item.Name}.";
                if (item is not ICarryable)
                    return "Nice try, you cant take this item. ";
            }
        }
        
        // Code cannot ever get here, but the compiler.
        throw new UnreachableException("Literally Impossible to get here.");
    }
    //TODO:THIS IS UNFINISHED
    
    //^^^^^^^^^^^^^^^
    //^^^^^^
    //^^^^^
    //^^^^^

    // TODO:  Results, Step 3d (Lesson 9, Meeting 3, together, at the end):  Use is a copy of Take.  It asks the same
    // question of the same list, and it can't do anything with the answer.  Don't fix it a second time.
    // Write it as a command of its own, the way Look and Go are:  a Use record in Command.cs, a "use" line in
    // CommandParser, and Use added to Exploration's ValidCommands.  Everything it needs from the GameData comes
    // back as a Result, so every Get gets a switch.  Which items can it use?  What does it say about the rest?
    // Then delete this Use, and fix the [Obsolete] message above the class.  Take stays here and waits.  It needs
    // more from Player than there is yet.
    public static string Look(GameData gameData, IReadOnlyList<string> parameters)
    {
        var message = gameData.Get(gameData.CurrentArea) switch
        {
            ErrorResult error => error.ErrorMessage,
            ValidationFailure validationFailure => string.Join("\n", validationFailure.ErrorMessages),
            Area area => Look(gameData, area, parameters) 
        };
        
        return message;
    }
    
    private static string Look(GameData gameData, Area area, IReadOnlyList<string> parameters)
    {
        if (parameters.Count == 0)
            return area.LookAround();

        var name = string.Join(' ', parameters);
        var label = area.Items.FirstOrDefault(l => l.Label.Equals(name, StringComparison.OrdinalIgnoreCase));

        return gameData.Get(label) switch
        {
            ErrorResult error => error.ErrorMessage,
            ValidationFailure validationFailure => string.Join("\n", validationFailure.ErrorMessages),
            Item item => item.Description
        };
    }
}
