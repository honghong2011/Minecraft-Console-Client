using System.Collections.Generic;
using MinecraftClient.Inventory.ItemPalettes;
using MinecraftClient.Protocol.Handlers.StructuredComponents.Core;

namespace MinecraftClient.Protocol.Handlers.StructuredComponents.Components._26_3;

/// <summary>
/// Compostable component (26.3): ResolvableInt layers = Either&lt;Int, ResourceKey&lt;ContextIntProvider&gt;&gt;.
/// </summary>
public class CompostableComponent263(DataTypes dataTypes, ItemPalette itemPalette, SubComponentRegistry subComponentRegistry)
    : StructuredComponent(dataTypes, itemPalette, subComponentRegistry)
{
    public bool IsConstant { get; set; } = true;
    public int Layers { get; set; }
    public string? ProviderKey { get; set; }

    public override void Parse(Queue<byte> data)
    {
        IsConstant = DataTypes.ReadNextBool(data);
        if (IsConstant)
        {
            Layers = DataTypes.ReadNextInt(data);
            ProviderKey = null;
        }
        else
        {
            ProviderKey = DataTypes.ReadNextString(data);
        }
    }

    public override Queue<byte> Serialize()
    {
        var bytes = new List<byte>();
        bytes.AddRange(DataTypes.GetBool(IsConstant));
        if (IsConstant)
            bytes.AddRange(DataTypes.GetInt(Layers));
        else
            bytes.AddRange(DataTypes.GetString(ProviderKey ?? string.Empty));
        return new Queue<byte>(bytes);
    }
}
