using System.Text.Json;
using TheWorld.GameMechanics;
using TheWorld.Engine;
using TheWorld.Display;

using static TheWorld.Rules.DiceRollStrategies;
using static TheWorld.Display.ConsoleExtensions;


// This is the one Random Number Generator for the whole program.  We inject it everywhere a roll happens.
Random rng = new();

// ─────────────────────────────────────────────────────────────────────────
//  Initialize the world
// ─────────────────────────────────────────────────────────────────────────

// This is the one GameData for the whole program.  WorldBuilder fills it, and sets CurrentArea to where we start.
GameData gameData = WorldBuilder.BuildWorld();

var gamedata = WorldBuilder.BuildWorld();
WorldBuilder.SaveWorld(gamedata, "gamedata.json");

//Console.WriteLine(JsonSerializer.Serialize(gameData));go 

Validated<string> name = "Kyroki";
Validated<string> fail = new ValidationFailure("Invalid name", "Name can't be empty");

foreach(var validated in new List<Validated<string>> {name,fail})
{
    var result = validated! switch
    {
        string s => s,
        ValidationFailure f => string.Join(",", f.ErrorMessages)
    };
    Console.WriteLine(result);
}


// TODO:  The player still isn't in the GameData.  That's the Chapter 8, Part Four exercise, and it isn't done here yet.
var player = PlayerBuilder
    .FromName("Kyroki")
    .WithHealthPoints(rng, Dice.D6 with { Count = 2, Modifier = 1 })
    .WithAbilities(rng, Dice.D20, ClampRoll(strategy: Advantage))
    .WithWallet(Money.Roll(rng, Dice.D100, Default))
    .Build();

// var named = TheWorld.Helpers.ValidateName(" 237238473874623438r");
//
// Console.WriteLine(named switch
// {
//     string s            => "Good: " + s,
//     ValidationFailure f => string.Join("  ", f.ErrorMessages),
// });


// Console.WriteLine(AbilityScore.Create(20, 2, 10, 10, 10, 25) switch
// {
//     AbilityScore a => a,
//     ValidationFailure f => throw new InvalidOperationException(string.Join("  ", f.ErrorMessages)),
//
// }); 

player.ShowSheet();
// TODO: List the actual commands in the game, and the player can type "help" to see them.  For now, just show a few of them.
Console.Info("Commands:  look, look <item>, go <place>, quit, take, take <item>");
Console.WriteLine();

// TODO:  Results, Step 3b (Lesson 9, Meeting 3):  After Step 3, Get hands back a Result, and the line below
// won't build:  a Result has no LookAround, and ?. can't skip it.  Two more Gets in GameMechanics/WorldBuilder.cs
// (the second tree, and the forest) break the same way.  Nothing a player types can make any of these three fail.
// If one does, somebody wrote the code wrong.  What should each one do?  Fix Program.cs first, then WorldBuilder.cs.
Console.WriteLine(gameData.Get(gameData.CurrentArea)?.LookAround() ?? "You are nowhere at all.");

// ─────────────────────────────────────────────────────────────────────────
//  The game loop:  read a command, do it, and let the command show what happened.  Again, until the player quits.
//  What the player can do right now depends on the GameState (see Engine/GameState.cs).
// ─────────────────────────────────────────────────────────────────────────

GameState gameState = new Exploration();
while (gameState is not GameOver)
{
    Console.Write("> ");
    var line = Console.ReadLine();

    // ReadLine hands back null when there's no more input at all (Ctrl+Z, or Ctrl+D on a Mac).  Treat it like quit.
    if (line is null)
        break;

    var input = CommandParser.Parse(line);

    gameState = gameState.Next(input, gameData, player, rng);
}

Success("Goodbye!");
