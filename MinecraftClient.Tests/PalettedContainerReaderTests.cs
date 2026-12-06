using System;
using System.Collections.Generic;
using System.IO;
using MinecraftClient.Mapping;
using MinecraftClient.Protocol.Handlers;

namespace MinecraftClient.Tests;

/// <summary>
/// Wire format tests for <see cref="PalettedContainerReader"/>, the decoder for the 1.18.1+ chunk section
/// block state and biome containers. A chunk column carries one block state container plus one biome
/// container per section, so these tests pin the framing that previously left whole sections unread and
/// printed "left N unread byte(s)" for every 26.3 chunk.
/// </summary>
public sealed class PalettedContainerReaderTests
{
    /// <summary>1.20.6, one of the last protocol families that prefixes containers with a data array length.</summary>
    private const int Before1215 = Protocol18Handler.MC_1_20_6_Version;

    /// <summary>1.21.5 and later infer the storage length from the bits per entry.</summary>
    private const int Since1215 = Protocol18Handler.MC_1_21_5_Version;

    /// <summary>26.1 added the fluid count to the section header.</summary>
    private const int Since261 = Protocol18Handler.MC_26_1_Version;

    /// <summary>
    /// Block state id that no palette maps to air. The reader drops a single valued section when its only
    /// block is air, and the legacy <see cref="Palette112"/> fallback still in place outside a connection
    /// decodes ids below 16 as block id 0, so these tests use an id that is solid for both the legacy and
    /// the modern palettes instead of depending on whichever palette happens to be active.
    /// </summary>
    private const int NonAirStateId = 16;

    private const int Current = Protocol18Handler.MC_26_3_Version;

    private static void WriteVarInt(List<byte> buffer, int value) => buffer.AddRange(DataTypes.GetVarInt(value));

    private static void WriteLong(List<byte> buffer, long value) => buffer.AddRange(DataTypes.GetLong(value));

    private static void WriteShort(List<byte> buffer, int value)
    {
        buffer.Add((byte)(value >> 8));
        buffer.Add((byte)value);
    }

    /// <summary>Pack the same value into every slot of a 64 bit word.</summary>
    private static long PackRepeated(int value, int bitsPerEntry)
    {
        long packed = 0;
        int valuesPerLong = 64 / bitsPerEntry;
        for (int index = 0; index < valuesPerLong; index++)
            packed |= (long)value << (index * bitsPerEntry);
        return packed;
    }

    private static int LongCountForBlockStates(int bitsPerEntry)
    {
        int valuesPerLong = 64 / bitsPerEntry;
        return (PalettedContainerReader.BlockStateEntryCount + valuesPerLong - 1) / valuesPerLong;
    }

    private static int LongCountForBiomes(int bitsPerEntry)
    {
        int valuesPerLong = 64 / bitsPerEntry;
        return (PalettedContainerReader.BiomeEntryCount + valuesPerLong - 1) / valuesPerLong;
    }

    private static Chunk? ReadBlockStates(int protocolVersion, List<byte> buffer, out int consumed, out Queue<byte> cache)
    {
        cache = new Queue<byte>(buffer);
        consumed = 0;
        return PalettedContainerReader.ReadBlockStates(new DataTypes(protocolVersion), protocolVersion, cache, ref consumed);
    }

    private static void SkipBiomes(int protocolVersion, List<byte> buffer, out int consumed, out Queue<byte> cache)
    {
        cache = new Queue<byte>(buffer);
        consumed = 0;
        PalettedContainerReader.SkipBiomes(new DataTypes(protocolVersion), protocolVersion, cache, ref consumed);
    }

    private static List<Chunk?> ReadSections(int protocolVersion, List<byte> buffer, out int consumed, out Queue<byte> cache)
    {
        cache = new Queue<byte>(buffer);
        consumed = 0;
        return PalettedContainerReader.ReadSections(new DataTypes(protocolVersion), protocolVersion, cache, ref consumed);
    }

    /// <summary>Append one complete all-air section: header, block state container, biome container.</summary>
    private static void WriteFlatSection(List<byte> buffer, int protocolVersion)
    {
        WriteShort(buffer, 0); // Non air block count
        if (protocolVersion >= Since261)
            WriteShort(buffer, 0); // Fluid count (26.1+)

        buffer.Add(0x00); // Block states: single valued palette
        WriteVarInt(buffer, 0); // Only value: air
        if (protocolVersion < Since1215)
            WriteVarInt(buffer, 0); // Data array length

        buffer.Add(0x00); // Biomes: single valued palette
        WriteVarInt(buffer, 1); // Only value: plains
        if (protocolVersion < Since1215)
            WriteVarInt(buffer, 0); // Data array length
    }

    [Fact]
    public void SingleValuedAirContainerIsNotAllocated()
    {
        List<byte> buffer = new();
        buffer.Add(0x00); // 0 bits per entry, single valued palette
        WriteVarInt(buffer, 0); // Air

        Chunk? chunk = ReadBlockStates(Current, buffer, out int consumed, out Queue<byte> cache);

        Assert.Null(chunk);
        Assert.Equal(buffer.Count, consumed);
        Assert.Empty(cache);
    }

    [Fact]
    public void SingleValuedContainerFillsWholeSection()
    {
        List<byte> buffer = new();
        buffer.Add(0x00);
        WriteVarInt(buffer, NonAirStateId);

        Chunk? chunk = ReadBlockStates(Current, buffer, out int consumed, out Queue<byte> cache);

        Assert.NotNull(chunk);
        Assert.Equal(NonAirStateId, chunk![0, 0, 0].StateId);
        Assert.Equal(NonAirStateId, chunk[15, 15, 15].StateId);
        Assert.Equal(2, consumed);
        Assert.Empty(cache);
    }

    [Fact]
    public void SingleValuedContainerReadsDataArrayLengthBefore1215()
    {
        List<byte> buffer = new();
        buffer.Add(0x00);
        WriteVarInt(buffer, NonAirStateId);
        WriteVarInt(buffer, 0); // Data array length, removed in 1.21.5

        Chunk? chunk = ReadBlockStates(Before1215, buffer, out int consumed, out Queue<byte> cache);

        Assert.NotNull(chunk);
        Assert.Equal(3, consumed);
        Assert.Empty(cache);
    }

    [Fact]
    public void IndirectPaletteDecodesEveryBlockSince1215()
    {
        const int bitsPerEntry = 4;
        int longCount = LongCountForBlockStates(bitsPerEntry);

        List<byte> buffer = new();
        buffer.Add(bitsPerEntry);
        WriteVarInt(buffer, 2); // Palette length
        WriteVarInt(buffer, 0); // Air
        WriteVarInt(buffer, 1); // Stone
        for (int index = 0; index < longCount; index++)
            WriteLong(buffer, PackRepeated(1, bitsPerEntry)); // Every entry maps to stone

        Chunk? chunk = ReadBlockStates(Current, buffer, out int consumed, out Queue<byte> cache);

        Assert.NotNull(chunk);
        Assert.Equal(1, chunk![0, 0, 0].StateId);
        Assert.Equal(1, chunk[15, 15, 15].StateId);
        // 1 byte bits per entry + 1 byte palette length + 2 palette entries + 256 storage longs
        Assert.Equal(2052, consumed);
        Assert.Equal(buffer.Count, consumed);
        Assert.Empty(cache);
    }

    [Fact]
    public void StorageOrderMapsFlattenedIndexToXThenZThenY()
    {
        const int bitsPerEntry = 4;
        const int valuesPerLong = 64 / bitsPerEntry;
        int longCount = LongCountForBlockStates(bitsPerEntry);

        List<byte> buffer = new();
        buffer.Add(bitsPerEntry);
        WriteVarInt(buffer, 4); // Palette length
        WriteVarInt(buffer, 16); // Palette entry 0
        WriteVarInt(buffer, 17); // Palette entry 1
        WriteVarInt(buffer, 18); // Palette entry 2
        WriteVarInt(buffer, 19); // Palette entry 3

        // Flat storage index i decomposes as (y << 8) | (z << 4) | x, with X fastest. Encode one palette
        // value per axis so a transposed axis becomes visible at a single block coordinate.
        for (int longIndex = 0; longIndex < longCount; longIndex++)
        {
            long packed = 0;
            for (int entry = 0; entry < valuesPerLong; entry++)
            {
                int flatIndex = longIndex * valuesPerLong + entry;
                if (flatIndex >= PalettedContainerReader.BlockStateEntryCount)
                    break;
                int value = ((flatIndex >> 8) & 1) * 2 + ((flatIndex >> 4) & 1);
                packed |= (long)value << (entry * bitsPerEntry);
            }
            WriteLong(buffer, packed);
        }

        Chunk? chunk = ReadBlockStates(Current, buffer, out int consumed, out Queue<byte> cache);

        Assert.NotNull(chunk);
        Assert.Equal(16, chunk![0, 0, 0].StateId);
        Assert.Equal(16, chunk[1, 0, 0].StateId); // X step: flat index 1
        Assert.Equal(17, chunk[0, 0, 1].StateId); // Z step: flat index 16
        Assert.Equal(18, chunk[0, 1, 0].StateId); // Y step: flat index 256
        Assert.Equal(buffer.Count, consumed);
        Assert.Empty(cache);
    }

    [Fact]
    public void IndirectPaletteReadsDataArrayLengthBefore1215()
    {
        const int bitsPerEntry = 4;
        int longCount = LongCountForBlockStates(bitsPerEntry);

        List<byte> buffer = new();
        buffer.Add(bitsPerEntry);
        WriteVarInt(buffer, 2);
        WriteVarInt(buffer, 0);
        WriteVarInt(buffer, 1);
        WriteVarInt(buffer, longCount); // Data array length, removed in 1.21.5
        for (int index = 0; index < longCount; index++)
            WriteLong(buffer, PackRepeated(1, bitsPerEntry));

        Chunk? chunk = ReadBlockStates(Before1215, buffer, out int consumed, out Queue<byte> cache);

        Assert.NotNull(chunk);
        Assert.Equal(1, chunk![15, 15, 15].StateId);
        Assert.Equal(buffer.Count, consumed);
        Assert.Empty(cache);
    }

    [Fact]
    public void DirectPaletteUsesGlobalIdsAboveEightBits()
    {
        const int bitsPerEntry = 15;
        int longCount = LongCountForBlockStates(bitsPerEntry);

        List<byte> buffer = new();
        buffer.Add(bitsPerEntry); // No palette, global block state ids
        for (int index = 0; index < longCount; index++)
            WriteLong(buffer, PackRepeated(1, bitsPerEntry));

        Chunk? chunk = ReadBlockStates(Current, buffer, out int consumed, out Queue<byte> cache);

        Assert.NotNull(chunk);
        Assert.Equal(1, chunk![7, 7, 7].StateId);
        Assert.Equal(buffer.Count, consumed);
        Assert.Empty(cache);
    }

    [Fact]
    public void LegacyProtocolRoundsSmallBitWidthsUpToFour()
    {
        const int bitsPerEntry = 2;
        const int widened = 4;
        int longCount = LongCountForBlockStates(widened);

        List<byte> buffer = new();
        buffer.Add(bitsPerEntry);
        WriteVarInt(buffer, 2);
        WriteVarInt(buffer, 0);
        WriteVarInt(buffer, 1);
        WriteVarInt(buffer, longCount); // The legacy branch widens 2 bits to 4 before reading the length
        for (int index = 0; index < longCount; index++)
            WriteLong(buffer, PackRepeated(1, widened));

        Chunk? chunk = ReadBlockStates(Protocol18Handler.MC_1_18_1_Version - 1, buffer, out int consumed, out Queue<byte> cache);

        Assert.NotNull(chunk);
        Assert.Equal(1, chunk![0, 0, 0].StateId);
        Assert.Equal(buffer.Count, consumed);
        Assert.Empty(cache);
    }

    [Fact]
    public void PaletteLengthZeroIsRejected()
    {
        List<byte> buffer = new();
        buffer.Add(4); // Indirect palette
        WriteVarInt(buffer, 0); // Invalid empty palette

        Assert.Throws<InvalidDataException>(() => { _ = ReadBlockStates(Current, buffer, out _, out _); });
    }

    [Fact]
    public void PaletteIndexOutsidePaletteIsRejected()
    {
        const int bitsPerEntry = 4;
        int longCount = LongCountForBlockStates(bitsPerEntry);

        List<byte> buffer = new();
        buffer.Add(bitsPerEntry);
        WriteVarInt(buffer, 2); // Palette of two entries
        WriteVarInt(buffer, 0);
        WriteVarInt(buffer, 1);
        for (int index = 0; index < longCount; index++)
            WriteLong(buffer, PackRepeated(2, bitsPerEntry)); // Index 2 does not exist

        Assert.Throws<InvalidDataException>(() => { _ = ReadBlockStates(Current, buffer, out _, out _); });
    }

    [Fact]
    public void BitsPerEntryAboveMaximumIsRejected()
    {
        List<byte> buffer = new();
        buffer.Add((byte)(PalettedContainerReader.MaxBitsPerEntry + 1));

        Assert.Throws<InvalidDataException>(() => { _ = ReadBlockStates(Current, buffer, out _, out _); });
    }

    [Fact]
    public void TruncatedDataArrayLengthIsRejectedBefore1215()
    {
        const int bitsPerEntry = 4;

        List<byte> buffer = new();
        buffer.Add(bitsPerEntry);
        WriteVarInt(buffer, 2);
        WriteVarInt(buffer, 0);
        WriteVarInt(buffer, 1);
        WriteVarInt(buffer, 1); // Declares 1 long but a 4 bit container needs 256

        Assert.Throws<InvalidDataException>(() => { _ = ReadBlockStates(Before1215, buffer, out _, out _); });
    }

    [Fact]
    public void BiomeContainerSkipsSingleValuedPalette()
    {
        List<byte> buffer = new();
        buffer.Add(0x00);
        WriteVarInt(buffer, 1);
        WriteVarInt(buffer, 0); // Data array length, only present before 1.21.5

        SkipBiomes(Before1215, buffer, out int consumed, out Queue<byte> cache);

        Assert.Equal(buffer.Count, consumed);
        Assert.Empty(cache);
    }

    [Fact]
    public void BiomeContainerSkipsImpliedLongsSince1215()
    {
        const int bitsPerEntry = 1;
        int longCount = LongCountForBiomes(bitsPerEntry);

        List<byte> buffer = new();
        buffer.Add(bitsPerEntry);
        WriteVarInt(buffer, 1); // Palette length
        WriteVarInt(buffer, 1); // Plains
        buffer.AddRange(new byte[longCount * 8]);

        SkipBiomes(Current, buffer, out int consumed, out Queue<byte> cache);

        // 1 byte bits per entry + 1 byte palette length + 1 byte biome id + 1 storage long
        Assert.Equal(11, consumed);
        Assert.Equal(buffer.Count, consumed);
        Assert.Empty(cache);
    }

    [Fact]
    public void SectionBufferReadsEveryOverworldSection()
    {
        const int overworldSections = 24; // -64..319
        List<byte> buffer = new();
        for (int index = 0; index < overworldSections; index++)
            WriteFlatSection(buffer, Current);

        List<Chunk?> sections = ReadSections(Current, buffer, out int consumed, out Queue<byte> cache);

        Assert.Equal(overworldSections, sections.Count);
        Assert.All(sections, section => Assert.Null(section));
        Assert.Equal(buffer.Count, consumed);
        Assert.Empty(cache);
    }

    [Fact]
    public void SectionBufferReadsFluidCountSince261()
    {
        List<byte> before = new();
        List<byte> current = new();
        WriteFlatSection(before, Since1215);
        WriteFlatSection(current, Current);

        ReadSections(Since1215, before, out int consumedBefore, out Queue<byte> cacheBefore);
        ReadSections(Current, current, out int consumedCurrent, out Queue<byte> cacheCurrent);

        Assert.Equal(before.Count, consumedBefore);
        Assert.Equal(current.Count, consumedCurrent);
        Assert.Equal(consumedBefore + 2, consumedCurrent); // The extra fluid count short
        Assert.Empty(cacheBefore);
        Assert.Empty(cacheCurrent);
    }

    [Fact]
    public void SectionBufferStopsAtSectionLimit()
    {
        List<byte> buffer = new();
        for (int index = 0; index < PalettedContainerReader.MaxChunkSectionCount + 4; index++)
            WriteFlatSection(buffer, Current);

        List<Chunk?> sections = ReadSections(Current, buffer, out int consumed, out Queue<byte> cache);

        Assert.Equal(PalettedContainerReader.MaxChunkSectionCount, sections.Count);
        Assert.Equal(PalettedContainerReader.MaxChunkSectionCount * 8, consumed);
        Assert.NotEmpty(cache);
    }

    [Fact]
    public void EmptySectionBufferReadsNoSections()
    {
        List<Chunk?> sections = ReadSections(Current, new List<byte>(), out int consumed, out Queue<byte> cache);

        Assert.Empty(sections);
        Assert.Equal(0, consumed);
    }
}
