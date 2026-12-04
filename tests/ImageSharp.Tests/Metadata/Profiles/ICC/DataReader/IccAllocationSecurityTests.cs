// Copyright (c) Six Labors.
// Licensed under the Apache License, Version 2.0.

using SixLabors.ImageSharp.Metadata.Profiles.Icc;
using Xunit;

namespace SixLabors.ImageSharp.Tests.Metadata.Profiles.ICC.DataReader
{
    [Trait("Profile", "Icc")]
    public class IccAllocationSecurityTests
    {
        [Theory]
        [InlineData(-1)]
        [InlineData(9)]
        [InlineData(int.MaxValue)]
        public void ReadBytesRejectsInvalidCount(int count)
        {
            var reader = new IccDataReader(new byte[8]);
            Assert.Throws<InvalidIccProfileException>(() => reader.ReadBytes(count));
        }

        [Fact]
        public void ReadClutRejectsZeroGrid()
        {
            var reader = new IccDataReader(new byte[16]);
            Assert.Throws<InvalidIccProfileException>(() => reader.ReadClut8(2, 1, new byte[] { 0, 2 }));
        }

        [Fact]
        public void ReadClutRejectsOversizedGrid()
        {
            var reader = new IccDataReader(new byte[16]);
            Assert.Throws<InvalidIccProfileException>(() => reader.ReadClut8(3, 3, new byte[] { 255, 255, 255 }));
        }

        [Fact]
        public void ReadClutAcceptsAsymmetricGrid()
        {
            var reader = new IccDataReader(new byte[6]);
            IccClut clut = reader.ReadClut8(2, 1, new byte[] { 2, 3 });
            Assert.Equal(6, clut.Values.Length);
        }

        [Fact]
        public void ReadClutRejectsTruncatedPayload()
        {
            var reader = new IccDataReader(new byte[5]);
            Assert.Throws<InvalidIccProfileException>(() => reader.ReadClut8(2, 1, new byte[] { 2, 3 }));
        }

        [Fact]
        public void RepeatedReadsExhaustSharedReaderBudget()
        {
            var reader = new IccDataReader(new byte[4096]);
            for (int i = 0; i < 254; i++)
            {
                reader.SetIndex(0);
                Assert.Equal(4096, reader.ReadBytes(4096).Length);
            }

            reader.SetIndex(0);
            Assert.Throws<InvalidIccProfileException>(() => reader.ReadBytes(4096));
        }

        [Fact]
        public void NestedTagParsingConsumesParentBudget()
        {
            var data = new byte[4096];
            var reader = new IccDataReader(data);
            var tag = new IccTagTableEntry((IccProfileTag)0, 0, (uint)data.Length);

            // Unknown tags retain their raw payload, charging the nested reader.
            reader.ReadIsolatedTagDataEntry(tag);
            for (int i = 0; i < 252; i++)
            {
                reader.SetIndex(0);
                reader.ReadBytes(data.Length);
            }

            reader.SetIndex(0);
            Assert.Throws<InvalidIccProfileException>(() => reader.ReadBytes(data.Length));
        }

        [Fact]
        public void NestedTagCopiesConsumeParentBudget()
        {
            var data = new byte[4096];
            var reader = new IccDataReader(data);
            for (int i = 0; i < 254; i++)
            {
                reader.SetIndex(0);
                reader.ReadBytes(data.Length);
            }

            var tag = new IccTagTableEntry((IccProfileTag)0, 0, (uint)data.Length);
            Assert.Throws<InvalidIccProfileException>(() => reader.ReadIsolatedTagDataEntry(tag));
        }

        [Theory]
        [InlineData(9U, 8U)]
        [InlineData(0U, 7U)]
        [InlineData(0U, 17U)]
        [InlineData(uint.MaxValue, 8U)]
        public void IsolatedTagRejectsInvalidRange(uint offset, uint size)
        {
            var reader = new IccDataReader(new byte[16]);
            var tag = new IccTagTableEntry((IccProfileTag)0, offset, size);
            Assert.Throws<InvalidIccProfileException>(() => reader.ReadIsolatedTagDataEntry(tag));
        }

        [Fact]
        public void ReadLut16RejectsOversizedCount()
        {
            var reader = new IccDataReader(new byte[8]);
            Assert.Throws<InvalidIccProfileException>(() => reader.ReadLut16(int.MaxValue));
        }
    }
}
