using System.Collections.Generic;
using MinecraftClient.Inventory.ItemPalettes;
using MinecraftClient.Protocol.Handlers.StructuredComponents.Core;

namespace MinecraftClient.Protocol.Handlers.StructuredComponents.Components._26_3;

/// <summary>
/// BrewingFuelComponent263 (26.3): ResolvableInt + ResolvableFloat.
/// Each Resolvable* is ByteBufCodecs.either(Constant(Int/Float), Reference(Identifier)).
/// </summary>
public class BrewingFuelComponent263(DataTypes dataTypes, ItemPalette itemPalette, SubComponentRegistry subComponentRegistry)
    : StructuredComponent(dataTypes, itemPalette, subComponentRegistry)
{
    public bool IsUsesConstant { get; set; } = true;
    public int Uses { get; set; }
    public string? UsesProviderKey { get; set; }

    public bool IsSpeedConstant { get; set; } = true;
    public float SpeedMultiplier { get; set; }
    public string? SpeedProviderKey { get; set; }

    public override void Parse(Queue<byte> data)
    {
        IsUsesConstant = DataTypes.ReadNextBool(data);
        if (IsUsesConstant)
        {
            Uses = DataTypes.ReadNextInt(data);
            UsesProviderKey = null;
        }
        else
        {
            UsesProviderKey = DataTypes.ReadNextString(data);
        }

        IsSpeedConstant = DataTypes.ReadNextBool(data);
        if (IsSpeedConstant)
        {
            SpeedMultiplier = DataTypes.ReadNextFloat(data);
            SpeedProviderKey = null;
        }
        else
        {
            SpeedProviderKey = DataTypes.ReadNextString(data);
        }
    }

    public override Queue<byte> Serialize()
    {
        var bytes = new List<byte>();
        bytes.AddRange(DataTypes.GetBool(IsUsesConstant));
        if (IsUsesConstant)
            bytes.AddRange(DataTypes.GetInt(Uses));
        else
            bytes.AddRange(DataTypes.GetString(UsesProviderKey ?? string.Empty));

        bytes.AddRange(DataTypes.GetBool(IsSpeedConstant));
        if (IsSpeedConstant)
            bytes.AddRange(DataTypes.GetFloat(SpeedMultiplier));
        else
            bytes.AddRange(DataTypes.GetString(SpeedProviderKey ?? string.Empty));

        return new Queue<byte>(bytes);
    }
}
