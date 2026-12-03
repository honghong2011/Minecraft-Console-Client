using System.Collections.Generic;
using MinecraftClient.Inventory.ItemPalettes;
using MinecraftClient.Protocol.Handlers.StructuredComponents.Core;
using MinecraftClient.Protocol.Message;

namespace MinecraftClient.Protocol.Handlers.StructuredComponents.Components._26_3;

/// <summary>
/// Sign text component (26.3): 4 message components, optional 4 filtered components, DyeColor (VarInt), glowing (bool).
/// Preserves raw NBT tags for lossless round-trip serialization.
/// </summary>
public class SignTextComponent263(DataTypes dataTypes, ItemPalette itemPalette, SubComponentRegistry subComponentRegistry)
    : StructuredComponent(dataTypes, itemPalette, subComponentRegistry)
{
    public List<string> Messages { get; set; } = new();
    public List<object?> MessagesNbt { get; set; } = new();
    public List<string>? FilteredMessages { get; set; }
    public List<object?>? FilteredMessagesNbt { get; set; }
    public int ColorId { get; set; }
    public bool HasGlowingText { get; set; }

    private static string DecodeComponentTag(object? tag) => tag switch
    {
        Dictionary<string, object> dict => ChatParser.ParseText(dict),
        string s => s,
        _ => string.Empty
    };

    public override void Parse(Queue<byte> data)
    {
        Messages = new List<string>(4);
        MessagesNbt = new List<object?>(4);
        for (var i = 0; i < 4; i++)
        {
            var tag = DataTypes.ReadNextNbtTag(data);
            MessagesNbt.Add(tag);
            Messages.Add(DecodeComponentTag(tag));
        }

        if (DataTypes.ReadNextBool(data))
        {
            FilteredMessages = new List<string>(4);
            FilteredMessagesNbt = new List<object?>(4);
            for (var i = 0; i < 4; i++)
            {
                var tag = DataTypes.ReadNextNbtTag(data);
                FilteredMessagesNbt.Add(tag);
                FilteredMessages.Add(DecodeComponentTag(tag));
            }
        }
        else
        {
            FilteredMessages = null;
            FilteredMessagesNbt = null;
        }

        ColorId = DataTypes.ReadNextVarInt(data);
        HasGlowingText = DataTypes.ReadNextBool(data);
    }

    public override Queue<byte> Serialize()
    {
        var bytes = new List<byte>();
        for (var i = 0; i < 4; i++)
        {
            var tag = i < MessagesNbt.Count ? MessagesNbt[i] : string.Empty;
            bytes.AddRange(DataTypes.GetNbtTag(tag ?? string.Empty));
        }

        if (FilteredMessagesNbt is not null)
        {
            bytes.AddRange(DataTypes.GetBool(true));
            for (var i = 0; i < 4; i++)
            {
                var tag = i < FilteredMessagesNbt.Count ? FilteredMessagesNbt[i] : string.Empty;
                bytes.AddRange(DataTypes.GetNbtTag(tag ?? string.Empty));
            }
        }
        else
        {
            bytes.AddRange(DataTypes.GetBool(false));
        }

        bytes.AddRange(DataTypes.GetVarInt(ColorId));
        bytes.AddRange(DataTypes.GetBool(HasGlowingText));
        return new Queue<byte>(bytes);
    }
}
