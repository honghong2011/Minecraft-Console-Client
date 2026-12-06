using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MinecraftClient.Mapping;

namespace MinecraftClient.Protocol.Handlers
{
    /// <summary>
    /// Decoder for the PalettedContainer and PalettedContainerRO wire formats used by chunk sections.
    /// </summary>
    /// <remarks>
    /// A container is written as: bits per entry (byte), then the palette (omitted for global ids),
    /// then the bit-packed storage. Since 1.21.5 the number of storage longs is implied by the bits
    /// per entry, while older versions prefix the storage with a VarInt long count. Values never
    /// straddle two longs (SimpleBitStorage), so a value is
    /// (storage[index / valuesPerLong] >> ((index % valuesPerLong) * bits)) &amp; mask.
    /// </remarks>
    internal static class PalettedContainerReader
    {
        /// <summary>Number of block state entries in one chunk section (16 x 16 x 16).</summary>
        public const int BlockStateEntryCount = 4096;

        /// <summary>Number of biome entries in one chunk section (4 x 4 x 4).</summary>
        public const int BiomeEntryCount = 64;

        /// <summary>Highest bits per entry value that can still be decoded.</summary>
        public const int MaxBitsPerEntry = 31;

        /// <summary>
        /// Read the block states paletted container of a chunk section and return the decoded section,
        /// or <c>null</c> when the whole section is air (the caller stores a null chunk for it).
        /// </summary>
        /// <param name="dataTypes">Data type reader to decode from</param>
        /// <param name="protocolVersion">Protocol version of the connection</param>
        /// <param name="cache">Cache for reading data</param>
        /// <param name="consumed">Running count of bytes consumed, incremented in place</param>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public static Chunk? ReadBlockStates(DataTypes dataTypes, int protocolVersion, Queue<byte> cache, ref int consumed)
        {
            byte bitsPerEntry = dataTypes.ReadNextByte(cache);
            consumed++;

            if (bitsPerEntry > MaxBitsPerEntry)
                throw new System.IO.InvalidDataException(string.Format(
                    "Block state container uses {0} bits per entry, which exceeds the supported maximum of {1}",
                    bitsPerEntry, MaxBitsPerEntry));

            // 1.18.1 introduced the single valued palette, which stores no storage at all.
            if (bitsPerEntry == 0 && protocolVersion >= Protocol18Handler.MC_1_18_1_Version)
            {
                uint singleValue = (uint)dataTypes.ReadNextVarIntTracked(cache, ref consumed);

                if (protocolVersion < Protocol18Handler.MC_1_21_5_Version)
                    dataTypes.SkipNextVarIntTracked(cache, ref consumed); // Data array length (removed in 1.21.5)

                Block singleBlock = new((ushort)singleValue);
                if (singleBlock.Type == Material.Air)
                    return null;

                Chunk singleValueChunk = new();
                for (int blockY = 0; blockY < Chunk.SizeY; blockY++)
                    for (int blockZ = 0; blockZ < Chunk.SizeZ; blockZ++)
                        for (int blockX = 0; blockX < Chunk.SizeX; blockX++)
                            singleValueChunk.SetWithoutCheck(blockX, blockY, blockZ, singleBlock);

                return singleValueChunk;
            }

            // Before 1.18.1 every indirect palette used at least 4 bits per entry.
            if (bitsPerEntry < 4 && protocolVersion < Protocol18Handler.MC_1_18_1_Version)
                bitsPerEntry = 4;

            // Palettes are used up to 8 bits per entry, above that global ids are stored directly.
            bool usePalette = bitsPerEntry <= 8;
            uint valueMask = (uint)((1 << bitsPerEntry) - 1);

            int paletteLength = usePalette ? dataTypes.ReadNextVarIntTracked(cache, ref consumed) : 0;
            if (usePalette && paletteLength <= 0)
                throw new System.IO.InvalidDataException(string.Format(
                    "Block state palette has an invalid length of {0} (bitsPerBlock: {1})", paletteLength, bitsPerEntry));

            uint[] palette = new uint[paletteLength];
            for (int i = 0; i < paletteLength; i++)
                palette[i] = (uint)dataTypes.ReadNextVarIntTracked(cache, ref consumed);

            int valuesPerLong = 64 / bitsPerEntry;
            int requiredLongCount = (BlockStateEntryCount + valuesPerLong - 1) / valuesPerLong;
            int longCount;
            if (protocolVersion >= Protocol18Handler.MC_1_21_5_Version)
            {
                // 1.21.5 removed the length prefix: the long count follows from the bits per entry.
                longCount = requiredLongCount;
            }
            else
            {
                longCount = dataTypes.ReadNextVarIntTracked(cache, ref consumed); // Data array length
                if (longCount < requiredLongCount)
                    throw new System.IO.InvalidDataException(string.Format(
                        "Block state container declares {0} longs but needs {1} (bitsPerBlock: {2})",
                        longCount, requiredLongCount, bitsPerEntry));
            }

            Chunk chunk = new();
            int valueIndex = 0;
            for (int storageIndex = 0; storageIndex < longCount; storageIndex++)
            {
                long packed = dataTypes.ReadNextLong(cache);

                if (valueIndex >= BlockStateEntryCount)
                    continue; // Trailing padding longs, nothing left to decode

                int valuesInLong = Math.Min(valuesPerLong, BlockStateEntryCount - valueIndex);
                for (int offset = 0; offset < valuesInLong; offset++, valueIndex++)
                {
                    uint containerValue = (uint)((packed >> (offset * bitsPerEntry)) & valueMask);

                    uint blockId;
                    if (usePalette)
                    {
                        if (containerValue >= (uint)paletteLength)
                            throw new System.IO.InvalidDataException(string.Format(
                                "Block ID {0} is outside Palette range 0-{1}! (bitsPerBlock: {2}, blockNumber: {3})",
                                containerValue, paletteLength - 1, bitsPerEntry, valueIndex));

                        blockId = palette[containerValue];
                    }
                    else
                        blockId = containerValue;

                    // Vanilla storage order is X fastest, then Z, then Y, so a flat index decomposes as
                    // (y << 8) | (z << 4) | x. Reading Y and Z straight out of the flat index transposes the
                    // two axes and moves every block to the wrong height.
                    chunk.SetWithoutCheck(valueIndex & 15, valueIndex >> 8, (valueIndex >> 4) & 15, new Block((ushort)blockId));
                }
            }

            consumed += longCount * 8;
            return chunk;
        }

        /// <summary>
        /// Skip the biomes paletted container of a chunk section. Biome data is not stored by the client.
        /// </summary>
        /// <param name="dataTypes">Data type reader to decode from</param>
        /// <param name="protocolVersion">Protocol version of the connection</param>
        /// <param name="cache">Cache for reading data</param>
        /// <param name="consumed">Running count of bytes consumed, incremented in place</param>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public static void SkipBiomes(DataTypes dataTypes, int protocolVersion, Queue<byte> cache, ref int consumed)
        {
            byte bitsPerEntry = dataTypes.ReadNextByte(cache);
            consumed++;

            if (bitsPerEntry > MaxBitsPerEntry)
                throw new System.IO.InvalidDataException(string.Format(
                    "Biome container uses {0} bits per entry, which exceeds the supported maximum of {1}",
                    bitsPerEntry, MaxBitsPerEntry));

            if (bitsPerEntry == 0)
            {
                // Single valued palette: one VarInt holding the only biome of the section.
                dataTypes.SkipNextVarIntTracked(cache, ref consumed);
                if (protocolVersion < Protocol18Handler.MC_1_21_5_Version)
                    dataTypes.SkipNextVarIntTracked(cache, ref consumed); // Data array length (removed in 1.21.5)
                return;
            }

            // Biome palettes are limited to 3 bits per entry, above that global ids are stored directly.
            if (bitsPerEntry <= 3)
            {
                int paletteLength = dataTypes.ReadNextVarIntTracked(cache, ref consumed);
                if (paletteLength <= 0)
                    throw new System.IO.InvalidDataException(string.Format(
                        "Biome palette has an invalid length of {0} (bitsPerEntry: {1})", paletteLength, bitsPerEntry));

                for (int i = 0; i < paletteLength; i++)
                    dataTypes.SkipNextVarIntTracked(cache, ref consumed);
            }

            int longCount;
            if (protocolVersion >= Protocol18Handler.MC_1_21_5_Version)
            {
                // 1.21.5 removed the length prefix: the long count follows from the bits per entry.
                int valuesPerLong = 64 / bitsPerEntry;
                longCount = (BiomeEntryCount + valuesPerLong - 1) / valuesPerLong;
            }
            else
            {
                longCount = dataTypes.ReadNextVarIntTracked(cache, ref consumed); // Data array length
                if (longCount < 0)
                    throw new System.IO.InvalidDataException(string.Format(
                        "Biome container declares an invalid data array length of {0} (bitsPerEntry: {1})",
                        longCount, bitsPerEntry));
            }

            dataTypes.DropData(longCount * 8, cache);
            consumed += longCount * 8;
        }

        /// <summary>
        /// Maximum number of chunk sections in one column. The largest vanilla dimension is 4064 blocks
        /// tall, which is 254 sections, so this only guards against a corrupt section buffer.
        /// </summary>
        public const int MaxChunkSectionCount = 256;

        /// <summary>
        /// Read every chunk section of a 1.18.1+ chunk column section buffer. The buffer holds exactly one
        /// block state container plus one biome container per section, so the sections are read until the
        /// buffer is empty; the dimension height is not used, because it is not known for custom
        /// dimensions and previously caused whole sections to be left unread.
        /// </summary>
        /// <param name="dataTypes">Data type reader to decode from</param>
        /// <param name="protocolVersion">Protocol version of the connection</param>
        /// <param name="cache">Cache for reading data</param>
        /// <param name="consumed">Running count of bytes consumed, incremented in place</param>
        /// <returns>Decoded sections, bottom to top; entries are <c>null</c> for all-air sections</returns>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public static List<Chunk?> ReadSections(DataTypes dataTypes, int protocolVersion, Queue<byte> cache, ref int consumed)
        {
            List<Chunk?> sections = new();
            while (cache.Count > 0 && sections.Count < MaxChunkSectionCount)
            {
                // Non-air block count inside the chunk section, for lighting purposes
                dataTypes.ReadNextShort(cache);
                consumed += 2;

                if (protocolVersion >= Protocol18Handler.MC_26_1_Version)
                {
                    dataTypes.ReadNextShort(cache); // Fluid count (26.1+)
                    consumed += 2;
                }

                sections.Add(ReadBlockStates(dataTypes, protocolVersion, cache, ref consumed));
                SkipBiomes(dataTypes, protocolVersion, cache, ref consumed);
            }

            return sections;
        }
    }
}
