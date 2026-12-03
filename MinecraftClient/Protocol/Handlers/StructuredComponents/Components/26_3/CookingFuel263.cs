using System.Collections.Generic;
using MinecraftClient.Inventory.ItemPalettes;
using MinecraftClient.Protocol.Handlers.StructuredComponents.Core;

namespace MinecraftClient.Protocol.Handlers.StructuredComponents.Components._26_3;

public class CookingFuelComponent263(DataTypes dataTypes, ItemPalette itemPalette, SubComponentRegistry subComponentRegistry)
    : StructuredComponent(dataTypes, itemPalette, subComponentRegistry)
{
    public int BurnTime { get; set; }
    public float SpeedMultiplier { get; set; }

    public override void Parse(Queue<byte> data)
    {
        BurnTime = DataTypes.ReadNextVarInt(data);
        // 26.3 resolves a float through a provider codec; the provider id is a VarInt.
        DataTypes.ReadNextVarInt(data);
        SpeedMultiplier = DataTypes.ReadNextFloat(data);
    }

    public override Queue<byte> Serialize()
    {
        var bytes = new List<byte>();
        bytes.AddRange(DataTypes.GetVarInt(BurnTime));
        bytes.AddRange(DataTypes.GetFloat(SpeedMultiplier));
        return new Queue<byte>(bytes);
    }
}
