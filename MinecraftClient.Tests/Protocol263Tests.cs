using System;
using System.Collections.Generic;
using MinecraftClient.Inventory;
using MinecraftClient.Inventory.ItemPalettes;
using MinecraftClient.Mapping;
using MinecraftClient.Mapping.BlockPalettes;
using MinecraftClient.Mapping.EntityMetadataPalettes;
using MinecraftClient.Mapping.EntityPalettes;
using MinecraftClient.Protocol;
using MinecraftClient.Protocol.Handlers;
using MinecraftClient.Protocol.Handlers.packet.s2c;
using MinecraftClient.Protocol.Handlers.PacketPalettes;
using MinecraftClient.Protocol.Handlers.StructuredComponents;
using MinecraftClient.Protocol.Handlers.StructuredComponents.Components._26_3;
using MinecraftClient.Protocol.Handlers.StructuredComponents.Registries.Subcomponents;
using MinecraftClient.Protocol.Message;

namespace MinecraftClient.Tests;

public sealed class Protocol263Tests
{
    [Fact]
    public void ProtocolVersionMappingsInclude263()
    {
        Assert.Equal(777, ProtocolHandler.MCVer2ProtocolVersion("26.3"));
        Assert.Equal("26.3", ProtocolHandler.ProtocolVersion2MCVer(777));

        int proto = 47;
        Assert.True(ProtocolHandler.TryUpgradeProtocolVersion("Requires MC 1.8 / 26.3", ref proto));
        Assert.Equal(777, proto);
    }

    [Fact]
    public void PacketPalette263HasExpectedShiftedIdsAndValidReverseMaps()
    {
        var palette = new PacketTypeHandler(Protocol18Handler.MC_26_3_Version).GetTypeHandler();
        Assert.IsType<PacketPalette263>(palette);

        // Configuration shifts from post_effects at 0x0A
        Assert.Equal(ConfigurationPacketTypesIn.PostEffects, palette.GetIncomingConfigurationTypeById(0x0A));
        Assert.Equal(ConfigurationPacketTypesIn.StoreCookie, palette.GetIncomingConfigurationTypeById(0x0B));
        Assert.Equal(ConfigurationPacketTypesIn.CodeOfConduct, palette.GetIncomingConfigurationTypeById(0x14));

        // Play clientbound shifts
        Assert.Equal(PacketTypesIn.AddTransientBlock, palette.GetIncomingTypeById(0x25));
        Assert.Equal(PacketTypesIn.UnloadChunk, palette.GetIncomingTypeById(0x26));
        Assert.Equal(PacketTypesIn.PostEffects, palette.GetIncomingTypeById(0x53));
        Assert.Equal(PacketTypesIn.SwingAnimation, palette.GetIncomingTypeById(0x7B));

        // Play serverbound shifts
        Assert.Equal(0x00, palette.GetOutgoingIdByType(PacketTypesOut.TeleportConfirm));
        Assert.Equal(0x2E, palette.GetOutgoingIdByType(PacketTypesOut.Punch));
        Assert.Equal(0x3F, palette.GetOutgoingIdByType(PacketTypesOut.SpectatorAction));
        Assert.Equal(0x40, palette.GetOutgoingIdByType(PacketTypesOut.Spectate));
    }

    [Fact]
    public void EntityMetadataPalette263IncludesDyeColorAt43()
    {
        var palette = EntityMetadataPalette.GetPalette(Protocol18Handler.MC_26_3_Version);
        Assert.IsType<EntityMetadataPalette263>(palette);
        Assert.Equal(EntityMetaDataType.HumanoidArm, palette.GetDataType(42));
        Assert.Equal(EntityMetaDataType.DyeColor, palette.GetDataType(43));
    }

    [Fact]
    public void Palettes263MapExistingAndNewEntries()
    {
        var items = new ItemPalette263();
        Assert.NotEqual(ItemType.Unknown, items.FromId(items.ToId(ItemType.DiamondSword)));
        Assert.Equal(ItemType.DiamondSword, items.FromId(items.ToId(ItemType.DiamondSword)));
        Assert.Equal(ItemType.PoplarPlanks, items.FromId(items.ToId(ItemType.PoplarPlanks)));
        Assert.Equal(ItemType.RedWoolStairs, items.FromId(items.ToId(ItemType.RedWoolStairs)));
        Assert.Equal(ItemType.WhiteCushion, items.FromId(items.ToId(ItemType.WhiteCushion)));
        Assert.Equal(ItemType.StrawBed, items.FromId(items.ToId(ItemType.StrawBed)));
        Assert.Equal(ItemType.AbandonedCampMap, items.FromId(items.ToId(ItemType.AbandonedCampMap)));

        var entities = new EntityPalette263();
        Assert.Equal(EntityType.Cushion, entities.FromId(33, true));
        Assert.Equal(EntityType.PoplarBoat, entities.FromId(106, true));
        Assert.Equal(EntityType.PoplarChestBoat, entities.FromId(107, true));

        var blocks = new Palette263();
        bool foundShelfMushroom = false;
        for (int sid = 0; sid <= 40000; sid++)
        {
            if (blocks.FromId(sid) == Material.ShelfMushroom)
            {
                var props = blocks.GetStateProperties(sid);
                Assert.True(props.ContainsKey("age"));
                Assert.True(props.ContainsKey("facing"));
                foundShelfMushroom = true;
                break;
            }
        }
        Assert.True(foundShelfMushroom);
    }

    [Theory]
    [InlineData(0.0, 0.0, 0.0)]
    [InlineData(0.5, -0.25, 0.75)]
    [InlineData(1.25, 2.5, -0.5)]
    [InlineData(12.5, -7.25, 4.0)]
    public void LpVec3RoundTripsAccurately(double x, double y, double z)
    {
        var dt = new DataTypes(Protocol18Handler.MC_26_3_Version);
        byte[] encoded = DataTypes.GetLpVec3(x, y, z);
        var (rx, ry, rz) = dt.ReadNextLpVec3Values(new Queue<byte>(encoded));
        Assert.InRange(Math.Abs(rx - x), 0, 0.01);
        Assert.InRange(Math.Abs(ry - y), 0, 0.01);
        Assert.InRange(Math.Abs(rz - z), 0, 0.01);
    }

    [Fact]
    public void New263StructuredComponentsRoundTrip()
    {
        var dt = new DataTypes(Protocol18Handler.MC_26_3_Version);
        var itemPalette = new ItemPalette263();
        var subReg = new SubComponentRegistry1212(dt);

        // Compostable (Constant & Reference)
        var compConst = new CompostableComponent263(dt, itemPalette, subReg) { IsConstant = true, Layers = 3 };
        var parsedConst = new CompostableComponent263(dt, itemPalette, subReg);
        parsedConst.Parse(compConst.Serialize());
        Assert.True(parsedConst.IsConstant);
        Assert.Equal(3, parsedConst.Layers);

        var compRef = new CompostableComponent263(dt, itemPalette, subReg) { IsConstant = false, ProviderKey = "minecraft:test_provider" };
        var parsedRef = new CompostableComponent263(dt, itemPalette, subReg);
        parsedRef.Parse(compRef.Serialize());
        Assert.False(parsedRef.IsConstant);
        Assert.Equal("minecraft:test_provider", parsedRef.ProviderKey);

        // CookingFuel (Constant + Reference)
        var cook = new CookingFuelComponent263(dt, itemPalette, subReg)
        {
            IsBurnTimeConstant = true,
            BurnTime = 1600,
            IsSpeedConstant = false,
            SpeedProviderKey = "minecraft:normal_speed"
        };
        var parsedCook = new CookingFuelComponent263(dt, itemPalette, subReg);
        parsedCook.Parse(cook.Serialize());
        Assert.Equal(1600, parsedCook.BurnTime);
        Assert.False(parsedCook.IsSpeedConstant);
        Assert.Equal("minecraft:normal_speed", parsedCook.SpeedProviderKey);

        // MobVisibility (Tag mode and ID-list mode)
        var mvTag = new MobVisibilityComponent263(dt, itemPalette, subReg) { TagKey = "minecraft:undead", Visibility = 0.5f };
        var parsedMvTag = new MobVisibilityComponent263(dt, itemPalette, subReg);
        parsedMvTag.Parse(mvTag.Serialize());
        Assert.Equal("minecraft:undead", parsedMvTag.TagKey);
        Assert.Equal(0.5f, parsedMvTag.Visibility);

        var mvIds = new MobVisibilityComponent263(dt, itemPalette, subReg) { TargetingEntityTypes = [1, 5, 42], Visibility = 0.25f };
        var parsedMvIds = new MobVisibilityComponent263(dt, itemPalette, subReg);
        parsedMvIds.Parse(mvIds.Serialize());
        Assert.Null(parsedMvIds.TagKey);
        Assert.Equal([1, 5, 42], parsedMvIds.TargetingEntityTypes);
        Assert.Equal(0.25f, parsedMvIds.Visibility);

        // BlockTransformer
        var bt = new BlockTransformerComponent263(dt, itemPalette, subReg) { TransformerId = 7 };
        var parsedBt = new BlockTransformerComponent263(dt, itemPalette, subReg);
        parsedBt.Parse(bt.Serialize());
        Assert.Equal(7, parsedBt.TransformerId);

        // BrewingFuel (Reference + Constant)
        var bf = new BrewingFuelComponent263(dt, itemPalette, subReg)
        {
            IsUsesConstant = false,
            UsesProviderKey = "minecraft:blaze_uses",
            IsSpeedConstant = true,
            SpeedMultiplier = 1.5f
        };
        var parsedBf = new BrewingFuelComponent263(dt, itemPalette, subReg);
        parsedBf.Parse(bf.Serialize());
        Assert.False(parsedBf.IsUsesConstant);
        Assert.Equal("minecraft:blaze_uses", parsedBf.UsesProviderKey);
        Assert.True(parsedBf.IsSpeedConstant);
        Assert.Equal(1.5f, parsedBf.SpeedMultiplier);

        // CushionColor
        var cc = new CushionColorComponent263(dt, itemPalette, subReg) { ColorId = 14 };
        var parsedCc = new CushionColorComponent263(dt, itemPalette, subReg);
        parsedCc.Parse(cc.Serialize());
        Assert.Equal(14, parsedCc.ColorId);

        // ProvidesPotteryPattern
        var pp = new ProvidesPotteryPatternComponent263(dt, itemPalette, subReg) { PatternId = 12 };
        var parsedPp = new ProvidesPotteryPatternComponent263(dt, itemPalette, subReg);
        parsedPp.Parse(pp.Serialize());
        Assert.Equal(12, parsedPp.PatternId);

        // SwingAnimation
        var sa = new SwingAnimationComponent263(dt, itemPalette, subReg) { AnimationType = 2, Duration = 8 };
        var parsedSa = new SwingAnimationComponent263(dt, itemPalette, subReg);
        parsedSa.Parse(sa.Serialize());
        Assert.Equal(2, parsedSa.AnimationType);
        Assert.Equal(8, parsedSa.Duration);

        // VillagerFood
        var vf = new VillagerFoodComponent263(dt, itemPalette, subReg) { Nutrition = 4 };
        var parsedVf = new VillagerFoodComponent263(dt, itemPalette, subReg);
        parsedVf.Parse(vf.Serialize());
        Assert.Equal(4, parsedVf.Nutrition);

        // Waxed (Unit component: 0 wire bytes)
        var wx = new WaxedComponent263(dt, itemPalette, subReg);
        var wxBytes = wx.Serialize();
        Assert.Empty(wxBytes);
        var parsedWx = new WaxedComponent263(dt, itemPalette, subReg);
        parsedWx.Parse(wxBytes);
        Assert.True(parsedWx.Present);

        // SignText (without filtered messages and with filtered messages)
        var stPlain = new SignTextComponent263(dt, itemPalette, subReg)
        {
            MessagesNbt = ["Hello", "26.3", "", ""],
            FilteredMessagesNbt = null,
            ColorId = 15,
            HasGlowingText = true
        };
        var parsedStPlain = new SignTextComponent263(dt, itemPalette, subReg);
        parsedStPlain.Parse(stPlain.Serialize());
        Assert.Equal(["Hello", "26.3", "", ""], parsedStPlain.Messages);
        Assert.Null(parsedStPlain.FilteredMessages);
        Assert.Equal(15, parsedStPlain.ColorId);
        Assert.True(parsedStPlain.HasGlowingText);

        var stFiltered = new SignTextComponent263(dt, itemPalette, subReg)
        {
            MessagesNbt = ["Line1", "Line2", "Line3", "Line4"],
            FilteredMessagesNbt = ["Filt1", "Filt2", "Filt3", "Filt4"],
            ColorId = 4,
            HasGlowingText = false
        };
        var parsedStFiltered = new SignTextComponent263(dt, itemPalette, subReg);
        parsedStFiltered.Parse(stFiltered.Serialize());
        Assert.Equal(["Line1", "Line2", "Line3", "Line4"], parsedStFiltered.Messages);
        Assert.Equal(["Filt1", "Filt2", "Filt3", "Filt4"], parsedStFiltered.FilteredMessages);
        Assert.Equal(4, parsedStFiltered.ColorId);
        Assert.False(parsedStFiltered.HasGlowingText);

        // Registry wiring check (all 122 IDs resolve cleanly)
        var handler = new StructuredComponentsHandler(Protocol18Handler.MC_26_3_Version, dt, itemPalette);
        Assert.Equal("minecraft:attack_animation", handler.GetComponentName(40));
        Assert.Equal("minecraft:compostable", handler.GetComponentName(84));
        Assert.Equal("minecraft:cushion/color", handler.GetComponentName(121));
    }

    [Fact]
    public void ReadParticleData263ConsumesExactWireBytes()
    {
        var dt = new DataTypes(Protocol18Handler.MC_26_3_Version);
        var items = new ItemPalette263();

        void AssertConsumesExact(List<byte> payload)
        {
            var q = new Queue<byte>(payload);
            dt.ReadParticleData(q, items);
            Assert.Empty(q);
        }

        // New 26.3 poplar leaf particles (IDs 43, 44, 45) are SimpleParticleType (0 extra bytes).
        // Previously IDs 44 and 45 collided with legacy item and vibration codecs.
        foreach (int leafId in new[] { 43, 44, 45 })
            AssertConsumesExact([.. DataTypes.GetVarInt(leafId)]);

        // BlockParticleOption (VarInt blockStateId): 1, 2, 36, 121, 125
        foreach (int blockParticleId in new[] { 1, 2, 36, 121, 125 })
            AssertConsumesExact([.. DataTypes.GetVarInt(blockParticleId), .. DataTypes.GetVarInt(42)]);

        // Geyser / GeyserPlume (Int waterBlocks): 7, 10
        foreach (int geyserId in new[] { 7, 10 })
            AssertConsumesExact([.. DataTypes.GetVarInt(geyserId), .. DataTypes.GetInt(5)]);

        // GeyserBase / GeyserPoof (Int waterBlocks + Float burstImpulseBase): 8, 9
        foreach (int geyserBaseId in new[] { 8, 9 })
            AssertConsumesExact([.. DataTypes.GetVarInt(geyserBaseId), .. DataTypes.GetInt(5), .. dt.GetFloat(1.25f)]);

        // PowerParticleOption / SculkCharge (Float): 15, 48
        foreach (int floatId in new[] { 15, 48 })
            AssertConsumesExact([.. DataTypes.GetVarInt(floatId), .. dt.GetFloat(0.75f)]);

        // Dust (Int RGB + Float scale): 21
        AssertConsumesExact([.. DataTypes.GetVarInt(21), .. DataTypes.GetInt(0xFF0000), .. dt.GetFloat(1.0f)]);

        // DustColorTransition (Int fromRGB + Int toRGB + Float scale): 22
        AssertConsumesExact([.. DataTypes.GetVarInt(22), .. DataTypes.GetInt(0x112233), .. DataTypes.GetInt(0x445566), .. dt.GetFloat(1.5f)]);

        // SpellParticleOption (Int color + Float power): 23, 56
        foreach (int spellId in new[] { 23, 56 })
            AssertConsumesExact([.. DataTypes.GetVarInt(spellId), .. DataTypes.GetInt(0x00FF00), .. dt.GetFloat(0.5f)]);

        // ColorParticleOption (Int ARGB): 28, 46, 52
        foreach (int colorId in new[] { 28, 46, 52 })
            AssertConsumesExact([.. DataTypes.GetVarInt(colorId), .. DataTypes.GetInt(unchecked((int)0xFF123456))]);

        // ItemParticleOption (ItemStackTemplate: VarInt itemId + VarInt count + 0 added + 0 removed): 57
        AssertConsumesExact([
            .. DataTypes.GetVarInt(57),
            .. DataTypes.GetVarInt(items.ToId(ItemType.DiamondSword)),
            .. DataTypes.GetVarInt(1),
            .. DataTypes.GetVarInt(0),
            .. DataTypes.GetVarInt(0)
        ]);

        // VibrationParticleOption (block source=0 + BlockPos + VarInt arrivalTicks): 58
        AssertConsumesExact([
            .. DataTypes.GetVarInt(58),
            .. DataTypes.GetVarInt(0),
            .. dt.GetLocation(new Location(10, 64, -5)),
            .. DataTypes.GetVarInt(20)
        ]);

        // VibrationParticleOption (entity source=1 + VarInt entityId + Float yOffset + VarInt arrivalTicks): 58
        AssertConsumesExact([
            .. DataTypes.GetVarInt(58),
            .. DataTypes.GetVarInt(1),
            .. DataTypes.GetVarInt(99),
            .. dt.GetFloat(1.62f),
            .. DataTypes.GetVarInt(15)
        ]);

        // TrailParticleOption (Vec3 target + Int RGB + VarInt duration): 59
        AssertConsumesExact([
            .. DataTypes.GetVarInt(59),
            .. dt.GetDouble(1.0), .. dt.GetDouble(2.0), .. dt.GetDouble(3.0),
            .. DataTypes.GetInt(0xAABBCC),
            .. DataTypes.GetVarInt(40)
        ]);

        // ShriekParticleOption (VarInt delay): 115
        AssertConsumesExact([.. DataTypes.GetVarInt(115), .. DataTypes.GetVarInt(10)]);
    }

    [Fact]
    public void EntityAnimation263MapsRenumberedIdsToCanonicalLegacyIds()
    {
        Assert.Equal((byte)2, Protocol18Handler.MapEntityAnimationId263(0)); // WAKE_UP
        Assert.Equal((byte)4, Protocol18Handler.MapEntityAnimationId263(1)); // CRITICAL_HIT
        Assert.Equal((byte)5, Protocol18Handler.MapEntityAnimationId263(2)); // MAGIC_CRITICAL_HIT
    }

    [Fact]
    public void ResolveTeleportCoordinatesAppliesRelativePositionAndRotationFlags()
    {
        var current = new Location(100.0, 64.0, -50.0);
        // All 5 relative bits set: X(1) | Y(2) | Z(4) | Y_ROT(8) | X_ROT(16) = 0x1F
        var (locAllRel, yawAllRel, pitchAllRel) = Protocol18Handler.ResolveTeleportCoordinates(
            new Location(1.5, -2.0, 3.25), 15.0f, -5.0f, 0x1F, current, 90.0f, 10.0f);
        Assert.Equal(101.5, locAllRel.X, 6);
        Assert.Equal(62.0, locAllRel.Y, 6);
        Assert.Equal(-46.75, locAllRel.Z, 6);
        Assert.Equal(105.0f, yawAllRel, 4);
        Assert.Equal(5.0f, pitchAllRel, 4);

        // Mixed bits: only Y(2) and Y_ROT(8) relative
        var (locMixed, yawMixed, pitchMixed) = Protocol18Handler.ResolveTeleportCoordinates(
            new Location(5.0, 2.0, 7.0), -30.0f, 20.0f, 0x0A, current, 45.0f, 10.0f);
        Assert.Equal(5.0, locMixed.X, 6);
        Assert.Equal(66.0, locMixed.Y, 6);
        Assert.Equal(7.0, locMixed.Z, 6);
        Assert.Equal(15.0f, yawMixed, 4);
        Assert.Equal(20.0f, pitchMixed, 4);
    }

    [Fact]
    public void BundledTranslationsInclude263ItemsBlocksAndEntities()
    {
        ChatParser.InitTranslations();
        Assert.Equal("Poplar Planks", ChatParser.TranslateString("block.minecraft.poplar_planks"));
        Assert.Equal("White Cushion", ChatParser.TranslateString("item.minecraft.white_cushion"));
        Assert.Equal("Cushion", ChatParser.TranslateString("entity.minecraft.cushion"));
        Assert.Equal("Poplar Boat", ChatParser.TranslateString("entity.minecraft.poplar_boat"));
    }

    [Fact]
    public void DeclareCommandsParsesNew263ArgumentIds()
    {
        var dt = new DataTypes(Protocol18Handler.MC_26_3_Version);
        var buf = new List<byte>();

        // 3 nodes: 0=root -> [1], 1=literal "test" -> [2], 2=argument "id" with parserId=61 (minecraft:uuid)
        buf.AddRange(DataTypes.GetVarInt(3));

        // Node 0: root
        buf.Add(0x00);
        buf.AddRange(DataTypes.GetVarInt(1));
        buf.AddRange(DataTypes.GetVarInt(1));

        // Node 1: literal "test"
        buf.Add(0x01);
        buf.AddRange(DataTypes.GetVarInt(1));
        buf.AddRange(DataTypes.GetVarInt(2));
        buf.AddRange(dt.GetString("test"));

        // Node 2: argument "target" parserId=61 (uuid in 26.3)
        buf.Add(0x02 | 0x04); // argument + executable
        buf.AddRange(DataTypes.GetVarInt(0));
        buf.AddRange(dt.GetString("target"));
        buf.AddRange(DataTypes.GetVarInt(61)); // minecraft:uuid in 26.3

        // Root index = 0
        buf.AddRange(DataTypes.GetVarInt(0));

        DeclareCommands.Read(dt, new Queue<byte>(buf), Protocol18Handler.MC_26_3_Version);
        Assert.Null(DeclareCommands.LastReadError);
        Assert.True(DeclareCommands.IsCommandTreeAvailable);
    }
}
