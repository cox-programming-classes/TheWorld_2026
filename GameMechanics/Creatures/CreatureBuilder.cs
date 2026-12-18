using TheWorld.Engine;
using static TheWorld.Helpers;

namespace TheWorld.GameMechanics.Creatures;

/// <summary>
/// Builds a <see cref="Creature"/> one part at a time.
///
/// Smaller than <see cref="PlayerBuilder"/>, on purpose.  A player is one of a
/// kind, so their numbers get rolled.  A creature comes from an archetype:
/// every goblin is built from the same goblin recipe, so its numbers get set
/// directly.
/// </summary>
public record CreatureBuilder
{
    // Default values for every part of a Creature, the same trick PlayerBuilder uses.
    private string _name = "Blob";
    private HealthPoints? _healthPoints;
    private AbilityScore? _abilities;
    private int _experienceReward = 0;
    
    private List<string> ValidationErrors = [];

    /// <summary>
    /// Does Nothing, except force every caller to start from FromName.
    /// </summary>
    private CreatureBuilder() { }

    /// <summary>
    /// Start with a FROM method.  A creature starts from the name of its archetype.
    /// </summary>
    public static CreatureBuilder FromName(string name)
    {
        var cb = new CreatureBuilder();
        var validatedName = ValidateString(name);

        if (validatedName is string n)
        {
            cb._name = n;
        }

        if (validatedName is ValidationFailure failure)
        {
            cb.ValidationErrors.AddRange(failure.ErrorMessages);
        }
        
        return cb;
    }
    
    public CreatureBuilder WithHealthPoints(Validated<HealthPoints> hp) => 
        hp switch 
        { 
            HealthPoints healthPoints => this with { _healthPoints = healthPoints }, 
            ValidationFailure failure => this with { ValidationErrors = [.. ValidationErrors, .. failure.ErrorMessages ]} 
        };

    public CreatureBuilder WithAbilities(Validated<AbilityScore> abilities) => 
        abilities switch
        {
            AbilityScore abilityScore => this with { _abilities = abilityScore },
            ValidationFailure failure => this with { ValidationErrors = [.. ValidationErrors, .. failure.ErrorMessages ]}
        };
    public CreatureBuilder WithExperienceReward(int xp) => this with { _experienceReward = xp };
    

    /// <summary>
    /// Puts the creature together from whatever parts have been set.
    /// StockCreatures still uses this one, so it hands back the Creature itself.
    /// </summary>
    public Validated<Creature> Build() =>
        this switch
        {
            { _healthPoints: null } => new ValidationFailure("Call WithHealthPoints()"),
            { _abilities: null } => new ValidationFailure("Call WithAbilities()"),
            { ValidationErrors.Count: > 0 } => new ValidationFailure(ValidationErrors),
            _ => Creature.Create(_name, _healthPoints, _abilities, _experienceReward)
        };

    /// <summary>
    /// Builds the creature and adds it to the game data, just like AreaBuilder and ItemBuilder do.
    /// Every call builds a brand-new Creature, so the same builder can make as many goblins as you want.
    /// TODO:  Return a Result Type, not NULL
    /// </summary>
    /// <returns>A label for the new creature, or null if it couldn't be added.</returns>
    /// <returns>A label for the new creature, or null if it couldn't be built or added.</returns>
    public CreatureReferenceLabel? Build(GameData gameData)
    {
        // TODO:  We haven't handled the Validation Failure branch:
        // Turn this entire method into a Switch Expression~
        if (Build() is Creature creature && gameData.TryAdd(creature))
            return new() { Id = creature.Id, Label = creature.Name };

        // TODO:  This creature needs to be stored into the Game Data!!!
        return null;
    }
}
