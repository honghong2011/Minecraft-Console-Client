using System.Collections.Generic;
using MinecraftClient.Inventory.ItemPalettes;
using MinecraftClient.Protocol.Handlers.StructuredComponents.Core;

namespace MinecraftClient.Protocol.Handlers.StructuredComponents.Components._26_3;

public class MobVisibilityComponent263(DataTypes dataTypes, ItemPalette itemPalette, SubComponentRegistry subComponentRegistry)
    : StructuredComponent(dataTypes, itemPalette, subComponentRegistry)
{
    public List<int> TargetingEntityTypes { get; set; } = new();
    public float Visibility { get; set; }

    public override void Parse(Queue<byte> data)
    {
        var count = DataTypes.ReadNextVarInt(data);
        TargetingEntityTypes = new List<int>(count);
        for (var i = 0; i < count; i++)
            TargetingEntityTypes.Add(DataTypes.ReadNextVarInt(data));
        Visibility = DataTypes.ReadNextFloat(data);
    }

    public override Queue<byte> Serialize()
    {
        var bytes = new List<byte>();
        bytes.AddRange(DataTypes.GetVarInt(TargetingEntityTypes.Count));
        foreach (var id in TargetingEntityTypes)
            bytes.AddRange(DataTypes.GetVarInt(id));
        bytes.AddRange(DataTypes.GetFloat(Visibility));
        return new Queue<byte>(bytes);
    }
}
