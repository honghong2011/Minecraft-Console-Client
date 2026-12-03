using System.Collections.Generic;
using MinecraftClient.Inventory.ItemPalettes;
using MinecraftClient.Protocol.Handlers.StructuredComponents.Core;

namespace MinecraftClient.Protocol.Handlers.StructuredComponents.Components._26_3;

public class WaxedComponent263(DataTypes dataTypes, ItemPalette itemPalette, SubComponentRegistry subComponentRegistry)
    : StructuredComponent(dataTypes, itemPalette, subComponentRegistry)
{
    public bool Present { get; set; } = true;

    public override void Parse(Queue<byte> data)
    {
        // Unit component: no payload on the wire.
        Present = true;
    }

    public override Queue<byte> Serialize()
    {
        var bytes = new List<byte>();
        // Unit component: nothing to serialize.
        return new Queue<byte>(bytes);
    }
}
