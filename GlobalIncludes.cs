// Check it out! An Alias!
// I'm giving a "Name" to the type which represents a Function that takes a Random number generator and a Dice,
// and then Returns an Integer (presumably from a dice-roll, but that's up to the programmer).
global using DiceRollStrategy = System.Func<System.Random, TheWorld.GameMechanics.Dice, int>;

// More Aliases!  One short name for each kind of ReferenceLabel (see GameData.cs).
global using AreaReferenceLabel = TheWorld.GameMechanics.ReferenceLabel<TheWorld.GameMechanics.Area>;
global using ItemReferenceLabel = TheWorld.GameMechanics.ReferenceLabel<TheWorld.GameMechanics.Item>;
global using CreatureReferenceLabel = TheWorld.GameMechanics.ReferenceLabel<TheWorld.GameMechanics.Creature>;
using System.Diagnostics.Tracing;
using System.Net.Security;
using TheWorld.Engine;
using System.Text.RegularExpressions;
    
namespace TheWorld;


/// <summary>
/// Small, general-purpose tools that are useful all over the project.
/// Because this lives in the `TheWorld` namespace, every `TheWorld.Something` namespace can see it without a `using`.
/// </summary>
public static class Helpers
{
    /// <summary>
    /// Use Pattern Matching to make sure a string is Valid.
    /// The `null` case is checked first so the compiler knows `input` can't be null by the last case.
    /// `string.IsNullOrWhiteSpace` then catches "" and "                 ".
    /// The `.Trim()` method gets rid of any leading or trailing White-Space characters.
    /// Usage:  Helpers.ValidateString(name, "Frank")
    ///
    /// TODO:  Results, Step 1 (Lesson 9, homework after Meeting 1):  A bad name never makes it out of here.  Hand ValidateString
    /// "   " and you get "Frank" back, and nobody ever finds out the name was blank.
    /// Write a new method next to this one:
    ///     public static Validated&lt;string&gt; ValidateName(string? input)
    /// It hands back the trimmed name when the name is good, and a ValidationFailure (in Engine/Unions.cs)
    /// when it isn't.  Check for EVERY problem you can think of, not just the first one you find:  blank,
    /// too long, characters a name shouldn't have.  A ValidationFailure can carry as many messages as you
    /// give it, so collect them all and report them together.
    /// Research:  "Regular Expressions" can check that a name is made up ONLY of letters, with sensible
    /// punctuation inside it.
    /// Leave ValidateString where it is for now.  The builders still use it, and Step 5 comes back for them.
    /// </summary>
    /// <returns>The trimmed input, or the fallback when there's nothing there but White-Space.</returns>
    public static string ValidateString(string? input, string fallback) =>
        input switch
        {
            null => fallback,
            var s when string.IsNullOrWhiteSpace(s) => fallback,
            _ => input.Trim()
        };

    /// <summary>
    /// Either get back a valid string or tell me WHY it was invalid
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>

    public static Validated<string> ValidateString(string? input) =>
        input switch
        {
            null => new ValidationFailure("input cannot be null"),
            var s when string.IsNullOrWhiteSpace(s) => new ValidationFailure("input cannot be empty"),
            _ => input.Trim()

    };
    
    public static Validated<string> ValidateName(string? input)
    {
        var problems = new List<string>();
        string name = (input ?? "").Trim();
        if (string.IsNullOrWhiteSpace(input))
        {
            problems.Add("Your name cannot be empty. Please choose a different name.");
        }

        if (name.Length > 20)
        {
            problems.Add("Your name is too long. Please choose a different name.");
        }

        if (!Regex.IsMatch(name, "^[a-zA-Z'-]+$"))
        {
            problems.Add("Your name does not fit into our guidelines for character names (uses only hyphens, upper and lowercase letters, and/or apostrophes). Please choose a different name.");
        }
        
        if (problems.Count == 0)
        {
            return name;
        }

        return new ValidationFailure(problems);
        
    }
}

//notes: made max of 20, character rule as including letters (uppercase and lowercase), apostrophes, and hyphens, and the blank name gets both the "character" message and "blank" message
