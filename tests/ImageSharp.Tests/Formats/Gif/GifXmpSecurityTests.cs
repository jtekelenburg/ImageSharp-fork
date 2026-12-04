// Copyright (c) Six Labors.
// Licensed under the Apache License, Version 2.0.

using System.IO;
using SixLabors.ImageSharp.Formats.Gif;
using Xunit;

namespace SixLabors.ImageSharp.Tests.Formats.Gif
{
    public class GifXmpSecurityTests
    {
        [Fact]
        public void ValidTrailerPreservesPayload()
        {
            byte[] data = CreateExtension();
            using var stream = new MemoryStream(data);
            var extension = GifXmpApplicationExtension.Read(stream, Configuration.Default.MemoryAllocator);
            Assert.Equal(new byte[] { 65, 66 }, extension.Data);
        }

        [Theory]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(257)]
        public void InvalidTrailerIsNotAccepted(int index)
        {
            byte[] data = CreateExtension();
            data[index] = 42;
            using var stream = new MemoryStream(data);
            var extension = GifXmpApplicationExtension.Read(stream, Configuration.Default.MemoryAllocator);
            Assert.Empty(extension.Data);
        }

        [Fact]
        public void ShortTrailerIsNotAccepted()
        {
            using var stream = new MemoryStream(new byte[] { 65, 66, 1, 255, 0 });
            var extension = GifXmpApplicationExtension.Read(stream, Configuration.Default.MemoryAllocator);
            Assert.Empty(extension.Data);
        }

        [Fact]
        public void ValidTrailerLeavesFollowingImageMarkerUnread()
        {
            byte[] data = CreateExtension();
            System.Array.Resize(ref data, data.Length + 1);
            data[data.Length - 1] = 0x2C;
            using var stream = new MemoryStream(data);
            var extension = GifXmpApplicationExtension.Read(stream, Configuration.Default.MemoryAllocator);
            Assert.Equal(new byte[] { 65, 66 }, extension.Data);
            Assert.Equal(0x2C, stream.ReadByte());
        }

        [Fact]
        public void OptionalLegacyTerminatorLeavesImageMarkerUnread()
        {
            byte[] data = CreateExtension();
            System.Array.Resize(ref data, data.Length + 2);
            data[data.Length - 1] = 0x2C;
            using var stream = new MemoryStream(data);
            var extension = GifXmpApplicationExtension.Read(stream, Configuration.Default.MemoryAllocator);
            Assert.Equal(new byte[] { 65, 66 }, extension.Data);
            Assert.Equal(0x2C, stream.ReadByte());
        }

        [Fact]
        public void MissingTerminatorIsRejected()
        {
            byte[] data = CreateExtension();
            using var stream = new MemoryStream(data, 0, data.Length - 1);
            var extension = GifXmpApplicationExtension.Read(stream, Configuration.Default.MemoryAllocator);
            Assert.Empty(extension.Data);
        }

        private static byte[] CreateExtension()
        {
            byte[] data = new byte[259];
            data[0] = 65;
            data[1] = 66;
            data[2] = 1;
            for (int i = 1; i < 256; i++)
            {
                data[2 + i] = (byte)(256 - i);
            }

            return data;
        }
    }
}
