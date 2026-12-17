using TheWorld.GameMechanics;
using static TheWorld.Display.ConsoleExtensions;
namespace TheWorld.Engine;
// <summary>
/// "look" describes the area you're in.
/// "look lantern" will examine one item in it, once somebody writes that part.
/// </summary>
public record Look(string CommandWord, IReadOnlyList<string> Parameters) : Command(CommandWord, Parameters)
{
    private GameState LookFrom(GameState gameState, Area area, GameData gameData)
    {
        if (Parameters.Count == 0)
        {
            Info(area.LookAround());
            return gameState;
        }
        
        // second word typed by the player.
        var targetName = Parameters[0];

        // TODO:  Ewww Gross a Nullable Reference? Really????  Lets make this a result.......
        var itemLabel = area.Items.FirstOrDefault(l => l.Label.Equals(targetName, StringComparison.OrdinalIgnoreCase));
        if (itemLabel is null)
        {
            Warn($"You don't see any {targetName} here.");
            return gameState;
        }
        var itemResult = gameData.Get(itemLabel);
        return itemResult switch
        {
            ErrorResult error => ReturnError(gameState, error),
            ValidationFailure failure => ReturnWarning(gameState, failure),
            Item item => LookAt(item, gameState)
        };
    }

    private GameState LookAt(Item item, GameState gameState)
    {
        Info(item.Description);
        return gameState;
    }
    
    public override GameState Execute(GameData gameData, GameState gameState)
    {
        var areaResult = gameData.Get(gameData.CurrentArea);

        return areaResult switch
        {
            ErrorResult error => ReturnError(gameState, error),
            ValidationFailure failure => ReturnWarning(gameState, failure),
            Area area => LookFrom(gameState, area, gameData)
        };
    }
}