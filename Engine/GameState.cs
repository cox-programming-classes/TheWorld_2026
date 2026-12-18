using TheWorld.Engine;
using TheWorld.GameMechanics;
using TheWorld.Rules;

using static TheWorld.Display.ConsoleExtensions;

namespace TheWorld.Engine;

public abstract record GameState
{
    public virtual IReadOnlyList<Type> ValidCommands => [];
    
    // TODO:  Overpromising again~~~~~~  This gotta be a result type, but this is lower priority.
    public abstract GameState Next(Command input, GameData gameData, Player player, Random rng);
}

public record Exploration : GameState
{
    public override IReadOnlyList<Type> ValidCommands => 
    [
        typeof(Look),
        typeof(Go),
        typeof(Take),
        //typeof(Use),
        typeof(Quit),
        typeof(UnknownCommand)
    ];

    public override GameState Next(Command input, GameData gameData, Player player, Random rng)
    {
        if(!ValidCommands.Contains(input.GetType()))
        {
            Error($"You can't do that right now.");
            return this;
        }
        
        return input.Execute(gameData, this);
    }
}

public record Combat (CreatureReferenceLabel Enemy, int EnemyHealth) : GameState
{
    public override IReadOnlyList<Type> ValidCommands => 
    [
        //TODO: typeof(Attack),
        //TODO: typeof(Run),
        typeof(UnknownCommand)
    ];
    public override GameState Next(Command input, GameData gameData, Player player, Random rng)
    {
        var validCommandsString = string.Join('\n', ValidCommands.Select(cmd => cmd.Name).Except(["UnknownCommand"]));
        
        // TODO: Combat Commands!
        return this;
    }
}


public record GameOver : GameState
{
    public override IReadOnlyList<Type> ValidCommands => 
    [
        typeof(UnknownCommand)
    ];

    public override GameState Next(Command input, GameData gameData, Player player, Random rng)
    {
        return this;
    }
}


/// <summary>
/// TODO: what is this?
/// </summary>
public record Rest : GameState
{
    public override IReadOnlyList<Type> ValidCommands => 
    [
        typeof(UnknownCommand)
    ];
    public override GameState Next(Command input, GameData gameData, Player player, Random rng)
    {
        /*
        TODO:  Rest Commands!
        if (input.CommandWord == "")
        {
            output = "You are now Resting. Try another command like wake to leave the rest state.";
            return this;
        }

        if (input.CommandWord == "wake")
        {
            output = "You wake up.";
            return new Wake();
        }

        output = "Zzz...";
        */
        return this;
    }

    /// <summary>
    /// TODO: what is this?
    /// </summary>
    public record Wake : GameState
    {
        public override IReadOnlyList<Type> ValidCommands => 
        [
            typeof(UnknownCommand)
        ];
        public override GameState Next(Command input, GameData gameData, Player player, Random rng)
        {
            /*
            TODO:  Wake Commands!
            if (input.CommandWord == "look")
            {
                output = "You are back in Exploration.";
                return new Exploration();
            }

            output = "Blink blink";
            */
            return this;
        }
    }
}