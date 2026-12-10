namespace TheWorld.Engine;
using TheWorld.GameMechanics;
using static TheWorld.Display.ConsoleExtensions;

/// <summary>
/// What the player typed, as a thing.  "go dark forest" becomes a Go, with CommandWord "go" and
/// Parameters ["dark", "forest"].
///
/// Every command is its own record, and every one of them can stand in the place of a Command.  That's
/// polymorphism:  the game loop holds a Command, and each kind knows what to do when it runs.
///
/// Execute does the command's work, shows the player what happened, and hands back the GameState the game
/// is in afterward.  (Most commands hand back the one they were given.  Quit hands back GameOver.)
/// </summary>
/// <param name="CommandWord">The first word, in lower case, so "GO" and "go" are the same command.  Empty if the player typed nothing.</param>
/// <param name="Parameters">Every word after the first, exactly as typed.  Empty if there was only one word.</param>
public abstract record Command(string CommandWord, IReadOnlyList<string> Parameters)
{
    // TODO:  Results, Step 6 (Lesson 9, Meeting 4):  Every command shows its own failures, and each one picks its
    // own color.  Go says "Go where?" with Warn, and UnknownCommand says "I don't know how to..." with Error,
    // and both are the player's mistake.  GameState.Next gets a GameState back, so it can't tell a command that
    // worked from one that didn't.  Change Execute to hand back a Result<GameState>:  the new state when the
    // command worked, and the reason when it didn't.  Then have GameState.Next show each case, in one place.
    // Which failures are ValidationFailures, and which are ErrorResults?  And does a command that worked still
    // show its own answer?
    // abstract: you can't make a plain Command, only a real kind like Go, Look, etc.
    public abstract GameState Execute(GameData gameData, GameState gameState);

}

/// <summary>
/// "go cave" moves you to a neighboring area, and shows you what's there.
/// </summary>
public record Go(string CommandWord, IReadOnlyList<string> Parameters) : Command(CommandWord, Parameters)
{
    public string Destination => string.Join(' ', Parameters);

    public override GameState Execute(GameData gameData, GameState gameState)
    {
        if (Parameters.Count == 0)
        {
            Warn("Go where?");
            return gameState;
        }

        var area = gameData.Get(gameData.CurrentArea);
        if (area is null)
        {
            Warn("You are nowhere at all.  (CurrentArea was never set.)");
            return gameState;
        }

        var neighbor = area.Neighbors.FirstOrDefault(n => n.Label.Equals(Destination, StringComparison.OrdinalIgnoreCase));

        if (neighbor is null || !gameData.TrySetCurrentArea(neighbor))
        {
            Warn($"You can't get to {Destination} from here.");
            return gameState;
        }

        Info(gameData.Get(neighbor)!.LookAround());
        return gameState;
    }
}

/// <summary>
/// "look" describes the area you're in.
/// "look lantern" will examine one item in it, once somebody writes that part.
/// </summary>
public record Look(string CommandWord, IReadOnlyList<string> Parameters) : Command(CommandWord, Parameters)
{
    public override GameState Execute(GameData gameData, GameState gameState)
    {
        var area = gameData.Get(gameData.CurrentArea);
        if (area is null)
        {
            Warn("You are nowhere at all.  (CurrentArea was never set.)");
            return gameState;
        }

        if (Parameters.Count == 0)
        {
            Info(area.LookAround());
            return gameState;
        }

        // TODO:  Look at (Lesson 9, Meeting 2, in class):  "look lantern" should examine the lantern.
        // Item names can have spaces in them, like "health potion", so every parameter is part of the name.
        // Find the item in the area's Items by its label, and hand back its Examine().
        // What should it say when the player asks for something that isn't here?
        Warn("You can't look at things yet.");
        return gameState;
    }
}

public record Quit(string CommandWord, IReadOnlyList<string> Parameters) : Command(CommandWord, Parameters)
{
    public override GameState Execute(GameData gameData, GameState gameState)
    {
        Warn("Quitting...");
        return new GameOver();
    }
}

public record Inventory(string CommandWord, IReadOnlyList<string> Parameters) : Command(CommandWord, Parameters)
{
    public override GameState Execute(GameData gameData, GameState gameState)
    {
        
        return gameState;
    }
}

/// <summary>
/// Anything the parser doesn't have a type for yet.  GameState still looks at its CommandWord.
/// </summary>
public record UnknownCommand(string CommandWord, IReadOnlyList<string> Parameters) : Command(CommandWord, Parameters)
{
    public override GameState Execute(GameData gameData, GameState gameState)
    {
        Error($"I don't know how to \"{CommandWord}\".");
        return gameState;
    }
}


