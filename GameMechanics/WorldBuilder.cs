using System.Text.Json;
using TheWorld.Engine;
using TheWorld.GameMechanics.Creatures;
using TheWorld.GameMechanics.StockEntities;

namespace TheWorld.GameMechanics;

/// <summary>
/// Builds the whole world, and hands back the GameData it lives in.
///
/// This is the one place the game's content gets written down.  Program.cs asks for a world and
/// gets one, ready to play:  every Area, Item, and Creature filed in the GameData, every way out
/// connected, and CurrentArea set to where the player starts.
///
/// It isn't a builder like AreaBuilder, with With... methods and a Build at the end.  It's one
/// static method that USES those builders, in the right order.
///
/// TODO:  This world is a placeholder.  Where it goes from here is up to us.
/// TODO:  Research (Serialization):  a second way to get a GameData, loaded from a file instead of
/// written out in code.  Something like WorldBuilder.LoadWorld(string path).
/// </summary>
public static class WorldBuilder
{
    public static Result<GameData> BuildWorld()
    {
        GameData gameData = new();

        // ---- The forest, from Chapter 8:  two trees and two goblins. ----

        var tree = ItemBuilder
            .FromName("Tree")
            .WithDescription("A big tree.  It has a lot of leaves.")
            .Build(gameData);

        var tree2 = ItemBuilder
            .FromName("Tree")
            .WithDescription("Another big tree.")
            .Build(gameData);

        // One recipe, as many goblins as we want.  The numbers are StockCreatures.Goblin's.
        var goblinRecipe = CreatureBuilder
            .FromName("Goblin")
            .WithHealthPoints(HealthPoints.Create(7, Dice.D6 with { Count = 2 }))
            .WithAbilities(AbilityScore.Create(8, 14, 10, 10, 8, 8))
            .WithExperienceReward(50);

        var forest = AreaBuilder
            .FromName("Forest")
            .WithDescription("A dark forest.  It has a lot of trees.")
            .WithItem(tree!)
            .WithItem(tree2!)
            .WithCreature(goblinRecipe.Build(gameData)!)
            .WithCreature(goblinRecipe.Build(gameData)!)
            .Build(gameData);
        
        //StockCreatures.JobuTupaki's numbers
        var jobuTupakiReference = CreatureBuilder
            .FromName("JobuTupaki")
            .WithHealthPoints(HealthPoints.Create(100, Dice.D10 with { Count = 2, Modifier = 5 }))
            .WithAbilities(AbilityScore.Create(16, 18, 16, 18, 17, 18)!)
            .WithExperienceReward(10000)
            .Build(gameData);
        
        var jasonLaboratory = AreaBuilder
            .FromName("JasonLaboratory")
            .WithDescription("A very mysterious laboratory with a very mysterious person. Noone knows which Jason it is")
            .WithItem(ItemBuilder.FromItem(StockItems.Banana).Build(gameData)!)
            .WithItem(ItemBuilder.FromItem(StockItems.TripleTSahur).Build(gameData)!)
            .WithItem(ItemBuilder.FromItem(StockItems.AcidicHandSanitizer).Build(gameData)!)
            .WithCreature(jobuTupakiReference!)
            .Build(gameData);
        
        var tHollandReference = CreatureBuilder
            .FromName("Tholland")
            .WithHealthPoints(HealthPoints.Create(20, Dice.D6 with { Count = 5, Modifier = -7 }))
            .WithAbilities(AbilityScore.Create(7, 18, 15, 2, 3, 18)!)
            .WithExperienceReward(120)
            .Build(gameData);

        var beach = AreaBuilder
            .FromName("Beach")
            .WithDescription("A sunny and breezy beach. Take a break here from the prisons of Winsor.")
            .WithItem(ItemBuilder.FromItem(StockItems.Banana).Build(gameData)!)
            .WithItem(ItemBuilder.FromItem(StockItems.TripleTSahur).Build(gameData)!)
            .WithCreature(tHollandReference!)
            .Build(gameData);

        // ---- The cave, from Chapter 8:  two more goblins and a wolf. ----

        // StockCreatures.Wolf's numbers.
        var wolfReference = CreatureBuilder
            .FromName("Wolf")
            .WithHealthPoints(HealthPoints.Create(11, Dice.D8 with { Count = 2, Modifier = 2 }))
            .WithAbilities(AbilityScore.Create(12, 15, 12, 3, 12, 6))
            .WithExperienceReward(50)
            .Build(gameData);
        
        var cave = AreaBuilder
            .FromName("Cave")
            .WithDescription("Damp, and it smells like goblin.")
            .WithCreature(goblinRecipe.Build(gameData)!)
            .WithCreature(goblinRecipe.Build(gameData)!)
            .WithCreature(wolfReference!)
            .WithItem(ItemBuilder.FromItem(StockItems.Banana).Build(gameData)!)
            .WithNeighbor(forest!)
            .Build(gameData);

        // ---- The clearing:  where the player starts, and a few things to pick up, use, or just look at. ----
        // StockItems hands back an Item, not a label, so FromItem copies its parts and Build(gameData) files it.

        var clearing = AreaBuilder
            .FromName("Clearing")
            .WithDescription("A patch of sunlight at the edge of the forest.  Someone camped here, not long ago.")
            .WithItem(ItemBuilder.FromItem(StockItems.Statue).Build(gameData)!)
            .WithItem(ItemBuilder.FromItem(StockItems.Lantern).Build(gameData)!)
            .WithItem(ItemBuilder.FromItem(StockItems.Locket).Build(gameData)!)
            .WithItem(ItemBuilder.FromItem(StockItems.HealthPotion).Build(gameData)!)
            .WithItem(ItemBuilder.FromItem(StockItems.Chest).Build(gameData)!)
            .WithCreature(tHollandReference!)
            .WithNeighbor(forest!)
            .Build(gameData);
        
      //  string json = JsonSerializer.Serialize(clearing!);
       // Console.WriteLine(json);
       
       //var area = gameData.Get(clearing!);
      // string json = JsonSerializer.Serialize(area);
      // Console.WriteLine(json);
       //var copy = JsonSerializer.Deserialize <Area> (json);

      // var creature = gameData.Get(wolf!);
      // string json2 = JsonSerializer.Serialize(creature);
      // Console.WriteLine(json2);
      // var copy2 = JsonSerializer.Deserialize <Creature> (json2);

        // ---- Ways out.  The forest was built first, so it learns about the others by Update. ----

        var areaResult = gameData.Get(forest);

        if (areaResult is ErrorResult error)
            return error;
        if(areaResult is ValidationFailure validationFailure)
            return validationFailure;

        if (areaResult is Area forestReally)
        {
            AreaBuilder.Edit(forestReally)
                .WithNeighbor(cave!)
                .WithNeighbor(clearing!)
                .Update(gameData);
        }
        // ---- Where the player starts. ----

        gameData.TrySetCurrentArea(clearing!);

        return gameData;
    }

    public static void SaveWorld(GameData gamedata, string path)
    {
        var itemDtos = gamedata.ReadItems.Values.
            Select(i => new ItemDto(i.Id, i.Name, i.Description)).
            ToList();
        
        var areaDtos = gamedata.ReadAreas.Values
            .Select(a => new AreaDto(a.Id, a.Name, a.Description, a.Items, a.Creatures, a.Neighbors)).
            ToList();
       
        var dto = new GameDataDto(itemDtos, areaDtos, gamedata.CurrentArea);
        
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(dto, options);
        File.WriteAllText(path, json);
        Console.WriteLine(Path.GetFullPath(path));
    }
 
}
