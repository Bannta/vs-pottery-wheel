using ProtoBuf;

namespace PotterWheelFork;

[ProtoContract]
public class ClayWheelModConfig
{
    [ProtoMember(1)] public int voxelsPerUse = 1;
    [ProtoMember(2)] public float poweredMultiplier = 2.0f;
    // when true, recipes that output more than one item (bricks, shingles, ...) are hidden from the wheel
    [ProtoMember(3)] public bool hideMultiOutputRecipes = false;

    public bool IsRecipeAllowed(Vintagestory.GameContent.ClayFormingRecipe recipe)
    {
        if (!hideMultiOutputRecipes) return true;
        return (recipe.Output.ResolvedItemstack?.StackSize ?? recipe.Output.Quantity) <= 1;
    }
}