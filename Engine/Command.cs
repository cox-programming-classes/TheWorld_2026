namespace TheWorld.Engine;
using TheWorld.GameMechanics;
using TheWorld.GameMechanics.Items;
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
    
    protected GameState ReturnError(GameState gameState, ErrorResult error)
    {
        Error(error.ErrorMessage);
        return gameState;
    }
    
    protected GameState ReturnWarn(GameState gameState, ValidationFailure failure)
    {
        Warn(string.Join("\n", failure.ErrorMessages));
        return gameState;
    }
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

    private GameState LookFrom(GameState gameState, Area area, GameDate gameData)
    {
        if (Parameters.Count == 0)
        {
            Info(area.LookAround());
            return gameState;
        }
            
        // TODO:  Look at:  "look lantern" should examine the lantern, "look goblin" the goblin, and "look cave" the cave.
        // Names can have spaces in them, like "health potion", so every parameter is part of the name.
        // The name could be in the area's Items, its Creatures, or its Neighbors.
        // What should it say when the player asks for something that isn't here?
        Warn("You can't look at things yet.");
        return gameState;
    }
    public override GameState Execute(GameData gameData, GameState gameState)
    
    {
        var areaResult = gameData.Get(gameData.CurrentArea);
        gameState = areaResult switch
        {
            ErrorResult error => ReturnError(gameState, error),
            ValidationFailure failure => ReturnWarn(gameState, failure),
            Area area => LookFrom(gameState, area, gameData),
            
            
        };
        
        

        
    }
}

/// <summary>
/// "take lantern" picks up one item in the area you're in.
///
/// TODO:  Starter code, written the old way.  It asks its questions with `is null`, from before Get handed
/// back a Result, so it doesn't build.  Give it the shape Commands.Look has:  a switch expression opens each
/// Result, and a second method does the work with a real Area.
/// TODO:  It only says that you took the item.  There's nowhere to put one yet, so the item stays where it is.
/// </summary>
public record Take(string CommandWord, IReadOnlyList<string> Parameters) : Command(CommandWord, Parameters)
{
    // Item names can have spaces in them, like "health potion", so every parameter is part of the name.
    public string ItemName => string.Join(' ', Parameters);

    public override GameState Execute(GameData gameData, GameState gameState)
    {
        if (Parameters.Count == 0)
        {
            Warn("Take what?");
            return gameState;
        }

        var area = gameData.Get(gameData.CurrentArea);
        if (area is null)
        {
            Warn("You are nowhere at all.  (CurrentArea was never set.)");
            return gameState;
        }

        var label = area.Items.FirstOrDefault(l => l.Label.Equals(ItemName, StringComparison.OrdinalIgnoreCase));

        var item = gameData.Get(label);
        if (item is null)
        {
            Warn($"You don't see any {ItemName} here.");
            return gameState;
        }

        if (item is not ICarryable)
        {
            Warn($"You can't take the {item.Name}.");
            return gameState;
        }

        Info($"You take the {item.Name}.");
        return gameState;
    }
}

/// <summary>
/// "use lantern" does something with one item in the area you're in.
///
/// TODO:  Starter code, written the old way.  It asks its questions with `is null`, from before Get handed
/// back a Result, so it doesn't build.  Give it the shape Commands.Look has:  a switch expression opens each
/// Result, and a second method does the work with a real Area.
/// TODO:  It only says that you used the item.  It never calls the item's own Use.
/// </summary>
public record Use(string CommandWord, IReadOnlyList<string> Parameters) : Command(CommandWord, Parameters)
{
    // Item names can have spaces in them, like "health potion", so every parameter is part of the name.
    public string ItemName => string.Join(' ', Parameters);

    public override GameState Execute(GameData gameData, GameState gameState)
    {
        if (Parameters.Count == 0)
        {
            Warn("Use what?");
            return gameState;
        }

        var area = gameData.Get(gameData.CurrentArea);
        if (area is null)
        {
            Warn("You are nowhere at all.  (CurrentArea was never set.)");
            return gameState;
        }

        var label = area.Items.FirstOrDefault(l => l.Label.Equals(ItemName, StringComparison.OrdinalIgnoreCase));

        var item = gameData.Get(label);
        if (item is null)
        {
            Warn($"You don't see any {ItemName} here.");
            return gameState;
        }

        if (item is not IUsable)
        {
            Warn($"You can't use the {item.Name}.");
            return gameState;
        }

        Info($"You use the {item.Name}.");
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
