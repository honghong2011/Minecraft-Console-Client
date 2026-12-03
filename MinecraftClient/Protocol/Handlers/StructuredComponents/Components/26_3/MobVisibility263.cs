using System.Collections.Generic;
using MinecraftClient.Inventory.ItemPalettes;
using MinecraftClient.Protocol.Handlers.StructuredComponents.Core;

namespace MinecraftClient.Protocol.Handlers.StructuredComponents.Components._26_3;

/// <summary>
/// MobVisibility component (26.3): HolderSet&lt;EntityType&lt;?&gt;&gt; targetingEntityTypes + float visibility.
/// </summary>
public class MobVisibilityComponent263(DataTypes dataTypes, ItemPalette itemPalette, SubComponentRegistry subComponentRegistry)
    : StructuredComponent(dataTypes, itemPalette, subComponentRegistry)
{
    public string? TagKey { get; set; }
    public List<int> TargetingEntityTypes { get; set; } = new();
    public float Visibility { get; set; }

    public override void Parse(Queue<byte> data)
    {
        TagKey = null;
        TargetingEntityTypes = new List<int>();
        var count = DataTypes.ReadNextVarInt(data) - 1;
        if (count == -1)
        {
            TagKey = DataTypes.ReadNextString(data);
        }
        else
        {
            for (var i = 0; i < count; i++)
                TargetingEntityTypes.Add(DataTypes.ReadNextVarInt(data));
        }

        Visibility = DataTypes.ReadNextFloat(data);
    }

    public override Queue<byte> Serialize()
    {
        var bytes = new List<byte>();
        if (TagKey is not null)
        {
            bytes.AddRange(DataTypes.GetVarInt(0));
            bytes.AddRange(DataTypes.GetString(TagKey));
        }
        else
        {
            bytes.AddRange(DataTypes.GetVarInt(TargetingEntityTypes.Count + 1));
            foreach (var id in TargetingEntityTypes)
                bytes.AddRange(DataTypes.GetVarInt(id));
        }

        bytes.AddRange(DataTypes.GetFloat(Visibility));
        return new Queue<byte>(bytes);
    }
}
