namespace TheWorld.GameMechanics.Items;

/// <summary>
/// Represents an item that can be used by a character in the game.
/// </summary>
public interface IUsable
{
    string Use(GameData gameData);
}