namespace TheWorld.GameMechanics.Items;

/// <summary>
/// Represents an item that can be carried by a character in the game.
/// </summary>
public interface ICarryable 
{ 
    int Weight { get; } 
}
