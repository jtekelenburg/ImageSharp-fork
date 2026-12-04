// Copyright (c) Six Labors.
// Licensed under the Apache License, Version 2.0.

using System;
using System.Collections.Generic;

namespace SixLabors.ImageSharp.Metadata.Profiles.Icc
{
    /// <summary>
    /// Reads and parses ICC data from a byte array
    /// </summary>
    internal sealed class IccReader
    {
        /// <summary>
        /// Reads an ICC profile
        /// </summary>
        /// <param name="data">The raw ICC data</param>
        /// <returns>The read ICC profile</returns>
        public IccProfile Read(byte[] data)
        {
            Guard.NotNull(data, nameof(data));
            Guard.IsTrue(data.Length >= 128, nameof(data), "Data length must be at least 128 to be a valid ICC profile");

            var reader = new IccDataReader(data);
            IccProfileHeader header = this.ReadHeader(reader);
            IccTagDataEntry[] tagData = this.ReadTagData(reader);

            return new IccProfile(header, tagData);
        }

        /// <summary>
        /// Reads an ICC profile header
        /// </summary>
        /// <param name="data">The raw ICC data</param>
        /// <returns>The read ICC profile header</returns>
        public IccProfileHeader ReadHeader(byte[] data)
        {
            Guard.NotNull(data, nameof(data));
            Guard.IsTrue(data.Length >= 128, nameof(data), "Data length must be at least 128 to be a valid profile header");

            var reader = new IccDataReader(data);
            return this.ReadHeader(reader);
        }

        /// <summary>
        /// Reads the ICC profile tag data
        /// </summary>
        /// <param name="data">The raw ICC data</param>
        /// <returns>The read ICC profile tag data</returns>
        public IccTagDataEntry[] ReadTagData(byte[] data)
        {
            Guard.NotNull(data, nameof(data));
            Guard.IsTrue(data.Length >= 128, nameof(data), "Data length must be at least 128 to be a valid ICC profile");

            var reader = new IccDataReader(data);
            return this.ReadTagData(reader);
        }

        private IccProfileHeader ReadHeader(IccDataReader reader)
        {
            reader.SetIndex(0);

            return new IccProfileHeader
            {
                Size = reader.ReadUInt32(),
                CmmType = reader.ReadAsciiString(4),
                Version = reader.ReadVersionNumber(),
                Class = (IccProfileClass)reader.ReadUInt32(),
                DataColorSpace = (IccColorSpaceType)reader.ReadUInt32(),
                ProfileConnectionSpace = (IccColorSpaceType)reader.ReadUInt32(),
                CreationDate = reader.ReadDateTime(),
                FileSignature = reader.ReadAsciiString(4),
                PrimaryPlatformSignature = (IccPrimaryPlatformType)reader.ReadUInt32(),
                Flags = (IccProfileFlag)reader.ReadInt32(),
                DeviceManufacturer = reader.ReadUInt32(),
                DeviceModel = reader.ReadUInt32(),
                DeviceAttributes = (IccDeviceAttribute)reader.ReadInt64(),
                RenderingIntent = (IccRenderingIntent)reader.ReadUInt32(),
                PcsIlluminant = reader.ReadXyzNumber(),
                CreatorSignature = reader.ReadAsciiString(4),
                Id = reader.ReadProfileId(),
            };
        }

        private IccTagDataEntry[] ReadTagData(IccDataReader reader)
        {
            IccTagTableEntry[] tagTable = this.ReadTagTable(reader);
            var entries = new List<IccTagDataEntry>(tagTable.Length);
            var store = new Dictionary<ulong, IccTagDataEntry>();
            var invalid = new HashSet<ulong>();

            foreach (IccTagTableEntry tag in tagTable)
            {
                ulong key = ((ulong)tag.Offset << 32) | tag.DataSize;
                if (invalid.Contains(key))
                {
                    continue;
                }

                IccTagDataEntry entry;
                if (store.ContainsKey(key))
                {
                    entry = store[key];
                }
                else
                {
                    try
                    {
                        entry = reader.ReadIsolatedTagDataEntry(tag);
                    }
                    catch
                    {
                        // Do not retry a malformed payload referenced by another tag.
                        invalid.Add(key);
                        continue;
                    }

                    store.Add(key, entry);
                }

                entry.TagSignature = tag.Signature;
                entries.Add(entry);
            }

            return entries.ToArray();
        }

        private IccTagTableEntry[] ReadTagTable(IccDataReader reader)
        {
            reader.SetIndex(0);
            uint declaredSize = reader.ReadUInt32();
            if (declaredSize < 132 || declaredSize > reader.DataLength)
            {
                return Array.Empty<IccTagTableEntry>();
            }

            reader.SetIndex(128);   // An ICC header is 128 bytes long

            uint tagCount = reader.ReadUInt32();

            // Prevent creating huge arrays because of corrupt profiles.
            // A normal profile usually has 5-15 entries
            if (tagCount > 100 || tagCount > (declaredSize - 132) / 12)
            {
                return Array.Empty<IccTagTableEntry>();
            }

            var table = new List<IccTagTableEntry>((int)tagCount);
            for (int i = 0; i < tagCount; i++)
            {
                uint tagSignature = reader.ReadUInt32();
                uint tagOffset = reader.ReadUInt32();
                uint tagSize = reader.ReadUInt32();

                // Exclude entries that have nonsense values and could cause exceptions further on
                if (tagOffset >= 132 + (tagCount * 12) &&
                    tagOffset <= declaredSize &&
                    tagSize >= 8 && tagSize <= declaredSize - tagOffset)
                {
                    table.Add(new IccTagTableEntry((IccProfileTag)tagSignature, tagOffset, tagSize));
                }
            }

            return table.ToArray();
        }
    }
}
