using System.Collections.Generic;
using MinecraftClient.Inventory.ItemPalettes;
using MinecraftClient.Protocol.Handlers.StructuredComponents.Core;

namespace MinecraftClient.Protocol.Handlers.StructuredComponents.Components._26_3;

/// <summary>
/// Sign text component (26.3). Holds four front-facing and optionally four filtered
/// component lines plus a dye color and glowing flag. Component lines are kept in
/// their decoded text form for display; the network round trip keeps the parsed text.
/// </summary>
public class SignTextComponent263(DataTypes dataTypes, ItemPalette itemPalette, SubComponentRegistry subComponentRegistry)
    : StructuredComponent(dataTypes, itemPalette, subComponentRegistry)
{
    public List<string> Messages { get; set; } = new();
    public List<string>? FilteredMessages { get; set; }
    public int ColorId { get; set; }
    public bool HasGlowingText { get; set; }

    public override void Parse(Queue<byte> data)
    {
        Messages = new List<string>(4);
        for (var i = 0; i < 4; i++)
            Messages.Add(DataTypes.ReadNextChat(data));

        if (DataTypes.ReadNextBool(data))
        {
            FilteredMessages = new List<string>(4);
            for (var i = 0; i < 4; i++)
                FilteredMessages.Add(DataTypes.ReadNextChat(data));
        }
        else
        {
            FilteredMessages = null;
        }

        ColorId = DataTypes.ReadNextVarInt(data);
        HasGlowingText = DataTypes.ReadNextBool(data);
    }

    public override Queue<byte> Serialize()
    {
        // Chat components cannot be re-serialized losslessly from plain text.
        throw new System.NotSupportedException(
            "SignText component round-trip serialization is not supported; it is read-only for inventory display.");
    }
}
