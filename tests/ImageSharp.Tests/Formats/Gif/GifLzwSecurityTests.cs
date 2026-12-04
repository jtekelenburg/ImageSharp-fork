// Copyright (c) Six Labors.
// Licensed under the Apache License, Version 2.0.

using System.IO;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.IO;
using Xunit;

namespace SixLabors.ImageSharp.Tests.Formats.Gif
{
    public class GifLzwSecurityTests
    {
        [Theory]
        [InlineData(-1, false)]
        [InlineData(0, false)]
        [InlineData(1, false)]
        [InlineData(2, true)]
        [InlineData(8, true)]
        [InlineData(11, true)]
        [InlineData(12, false)]
        [InlineData(13, false)]
        [InlineData(255, false)]
        public void MinimumCodeSizeIsBounded(int size, bool expected)
        {
            Assert.Equal(expected, LzwDecoder.IsValidMinCodeSize(size));
        }

        [Fact]
        public void TruncatedBlockIsRejected()
        {
            using var input = new MemoryStream(new byte[] { 3, 4 });
            using var stream = new BufferedReadStream(Configuration.Default, input);
            using var decoder = new LzwDecoder(Configuration.Default.MemoryAllocator, stream, 2);
            Assert.Throws<InvalidImageContentException>(() => decoder.DecodePixelRow(new byte[1]));
        }

        [Fact]
        public void InvalidInitialDictionaryCodeIsRejected()
        {
            using var input = new MemoryStream(new byte[] { 1, 6, 0 });
            using var stream = new BufferedReadStream(Configuration.Default, input);
            using var decoder = new LzwDecoder(Configuration.Default.MemoryAllocator, stream, 2);
            Assert.Throws<InvalidImageContentException>(() => decoder.DecodePixelRow(new byte[1]));
        }

        [Fact]
        public void EndCodeDoesNotConsumeFollowingBlocks()
        {
            using var input = new MemoryStream(new byte[] { 1, 5, 0, 0x2C });
            using var stream = new BufferedReadStream(Configuration.Default, input);
            using var decoder = new LzwDecoder(Configuration.Default.MemoryAllocator, stream, 2);
            decoder.DecodePixelRow(new byte[1]);
            long position = stream.Position;
            decoder.DecodePixelRow(new byte[1]);
            Assert.Equal(position, stream.Position);
            Assert.Equal(0, stream.ReadByte());
            Assert.Equal(0x2C, stream.ReadByte());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void EndCodeIgnoresBufferedTrailingCodes(bool skip)
        {
            // Three-bit codes: literal 1, end 5, trailing literal 3.
            using var input = new MemoryStream(new byte[] { 2, 0xE9, 0, 0, 0x2C });
            using var stream = new BufferedReadStream(Configuration.Default, input);
            using var decoder = new LzwDecoder(Configuration.Default.MemoryAllocator, stream, 2);
            if (skip)
            {
                decoder.SkipIndices(2);
            }
            else
            {
                byte[] first = new byte[2];
                decoder.DecodePixelRow(first);
                Assert.Equal(new byte[] { 1, 0 }, first);
            }

            long position = stream.Position;
            byte[] next = { 255, 255 };
            decoder.DecodePixelRow(next);
            Assert.Equal(new byte[2], next);
            Assert.Equal(position, stream.Position);
            Assert.Equal(0, stream.ReadByte());
            Assert.Equal(0x2C, stream.ReadByte());
        }

        [Fact]
        public void EmptyBlockPreservesTerminator()
        {
            using var input = new MemoryStream(new byte[] { 0, 0x2C });
            using var stream = new BufferedReadStream(Configuration.Default, input);
            using var decoder = new LzwDecoder(Configuration.Default.MemoryAllocator, stream, 2);
            decoder.DecodePixelRow(new byte[1]);
            decoder.DecodePixelRow(new byte[1]);
            Assert.Equal(0, stream.ReadByte());
            Assert.Equal(0x2C, stream.ReadByte());
        }
    }
}
