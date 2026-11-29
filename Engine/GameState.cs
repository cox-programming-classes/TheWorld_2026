using TheWorld.Engine;
using TheWorld.GameMechanics;
using TheWorld.Rules;

namespace TheWorld.Engine;

// TODO:  Results, Step 3b (Lesson 9, Meeting 3):  After Step 3, every Get in here hands back a Result, and
// "attack" is where four of the errors are.  Before Step 3, they were the four warnings.
// Give each Get a switch, the way Look and Go have one.  Next hands back two things, the next state and the
// output, so a switch arm here has to make a pair of them.  Chapter 2's tuples can.
// Do this one after the three errors outside Engine:  the one where Program.cs shows the start of the game, and
// the two Gets in WorldBuilder.cs.  Nothing a player types can make those three fail.  What should they do?

public abstract record GameState
{
    public abstract GameState Next(Command input, GameData gameData, Player player, Random rng);
}

public record Exploration : GameState
{
    public override GameState Next(Command input, GameData gameData, Player player, Random rng)
    {
        // Look and Go know how to run themselves.  Every other command is still matched by its word, below.
        if (input is Look or Go or Quit or UnknownCommand)
            return input.Execute(gameData, this);


        return this;
    }
}

public record Combat (CreatureReferenceLabel Enemy, int EnemyHealth) : GameState
{
    public override GameState Next(Command input, GameData gameData, Player player, Random rng)
    {
        // TODO: Combat Commands!
        return this;
    }
}


public record GameOver : GameState
{
    public override GameState Next(Command input, GameData gameData, Player player, Random rng)
    {
        return this;
    }
}

public record Rest : GameState
{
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

    public record Wake : GameState
    {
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