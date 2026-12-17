using TheWorld.Engine;
using static TheWorld.Helpers;
using static TheWorld.Rules.DiceRollStrategies;
namespace TheWorld.GameMechanics.Players;

/// <summary>
/// Builds a <see cref="Player"/> one part at a time.
///
/// Start from a name with FromName.  Each part gets its own With... method,
/// and Build() puts the finished player together.  Any part you skip keeps its
/// default.
///
/// The builder is a record, so every With... hands back a new copy with one
/// part changed.  The builder you called it on is left exactly as it was.
/// </summary>
public record PlayerBuilder
{
    
    // Default values for every part of a Character.  This is ONE WAY (not
    // necessarily a GOOD way) to guarantee that Build() always makes a valid
    // Character...
    // TODO:  Find a better way!
    private string? _name;
    private PlayerLevel _level = PlayerLevel.Level1;
    private HealthPoints? _healthPoints; // HealthPoints.Create(20);

    private AbilityScore? _abilities; 
        /*= AbilityScore.Create(10, 10, 10, 10, 10, 10) switch
    {
        AbilityScore a => a,
        ValidationFailure f => throw new InvalidOperationException()
    };*/
    private Money _wallet = Money.Default;

    private List<string> _validationErrors = [];

    /// <summary>
    /// Does Nothing, except force every caller to start from one of the From... Factory Methods.
    /// </summary>
    private PlayerBuilder() { }

    /// <summary>
    /// Start with a FROM method.  The first natural place to start is the player's name.
    /// </summary>
    /// <param name="name">Checked by Helpers.ValidateString, in GlobalIncludes.cs.</param>
    public static PlayerBuilder FromName(string name)
    {
        var pb = new PlayerBuilder();
        var validatedName = ValidateString(name);

        if (validatedName is string n)
        {
            pb._name = n;
        }

        if (validatedName is ValidationFailure failure)
        {
            pb._validationErrors.AddRange(failure.ErrorMessages);
        }
        
        return pb;
    }

    //------------------------------------------------------------------------------------
    // With methods are how we "Build" the Player from its constituent parts.
    // Blindly handing the values to the class is the most basic way to do this,
    // and it checks no more than the Factory method we wrote in Lesson 5.
    // Which means we can do better!
    //------------------------------------------------------------------------------------
    
    public PlayerBuilder WithLevel(PlayerLevel level) => this with { _level = level };

    public PlayerBuilder WithHealthPoints(Validated<HealthPoints> hp) =>
        hp switch
        {
            HealthPoints healthPoints => this with { _healthPoints = healthPoints },
            ValidationFailure failure => this with { _validationErrors = [.. _validationErrors, .. failure.ErrorMessages ]}
        };
    public PlayerBuilder WithAbilities(Validated<AbilityScore> abilities) => 
        abilities switch
        {
            AbilityScore abilityScore => this with { _abilities = abilityScore },
            ValidationFailure failure => this with { _validationErrors = [.. _validationErrors, .. failure.ErrorMessages ]}
        };
    
    
    public PlayerBuilder WithWallet(Money wallet) => this with { _wallet = wallet };
    
    /// <summary>
    /// Life is more exciting when you've got randomness in play.
    /// Rolls the hit dice for max health, using ClampRoll's rules:  anything from 3 up to the
    /// most those dice can roll.
    /// </summary>
    /// <param name="rng">Where the randomness comes from.</param>
    /// <param name="hitDice">The dice this character rolls for health.  They're kept on the HealthPoints too.</param>
    public PlayerBuilder WithHealthPoints(Random rng, Dice hitDice) => this with 
        { _healthPoints = HealthPoints.Roll(rng, hitDice, ClampRoll(3, hitDice.Maximum)) };

    /// <summary>
    /// Here's the traditional hard-core way to do this.
    /// 3d6 for each score, rolled in order, and whatever comes up is what you get.
    /// You could end up with all 3s or all 18s.  And you only get one shot.
    /// </summary>
    /// <param name="rng">Where the randomness comes from.</param>
    public PlayerBuilder WithAbilities(Random rng) => this with
        { _abilities = AbilityScore.Roll(rng, Dice.D6 with { Count = 3 }, Default) };
    
    /// <summary>
    /// The Fully Strategy Based approach gives the programmer the power to manipulate the outcome, or to
    /// create undesirable ones.  The scores come back unchecked.  That responsibility is outsourced to the
    /// DiceRollStrategy you hand in.
    /// </summary>
    /// <param name="rng">Where the randomness comes from.</param>
    /// <param name="dice">The dice rolled for each score.</param>
    /// <param name="strategy">How each score gets rolled.  Called six times, once per score.</param>
    public PlayerBuilder WithAbilities(Random rng, Dice dice, DiceRollStrategy strategy) => this with
        { _abilities = AbilityScore.Roll(rng, dice, strategy) };

    /// <summary>
    /// Rolls for starting gold, the same way WithAbilities rolls for scores.
    /// The gold comes back unchecked too, so the strategy decides what's sensible.
    /// </summary>
    /// <param name="rng">Where the randomness comes from.</param>
    /// <param name="dice">The dice rolled for gold.</param>
    /// <param name="strategy">How the gold gets rolled.</param>
    public PlayerBuilder WithWallet(Random rng, Dice dice, DiceRollStrategy strategy) => this with
        { _wallet = Money.Roll(rng, dice, strategy) };

    /// <summary>
    /// Puts the player together from whatever parts have been set.
    ///
    /// TODO:  Results, Step 5 (Lesson 9):  FromName quietly swaps a blank name for "Frank".  Make Build check
    /// the player instead, and return Validated&lt;Player&gt;.
    /// Use your ValidateName from Step 1 (and keep FromName from hiding the problem first).  If the name is bad
    /// AND the ability scores are bad, the ValidationFailure should list both, not just the first one found.
    /// You'll need a way to take two or more Validated values and either keep all the good values or merge all
    /// the messages.  What does that code look like?  Where should it live?
    /// Then fix Program.cs.  What should the game do when the character sheet is invalid?
    /// </summary>
    public Validated<Player> Build() =>
        this switch
        {
            { _name: null } => new ValidationFailure("Start from FromName ()"),
            { _healthPoints: null } => new ValidationFailure("Call WithHealthPoints()"),
            { _abilities: null } => new ValidationFailure("Call WithAbilities()"),
            { _validationErrors.Count: > 0 } => new ValidationFailure(_validationErrors),
            _ => Player.Create(_name, _level, _healthPoints, _abilities, _wallet)
        };
    
    #region Future Projects!
    /// <summary>
    /// TODO:  Research:  JSON Serialization of Objects.
    /// </summary>
    /// <exception cref="NotImplementedException">Always, for now.</exception>
    public static PlayerBuilder FromJson(string jsonString) => 
        throw new NotImplementedException("Not yet implemented");
    #endregion
}
