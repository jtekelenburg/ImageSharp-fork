// Copyright (c) Six Labors.
// Licensed under the Apache License, Version 2.0.

using System;
using System.IO;
using SixLabors.ImageSharp.Formats.Tiff.Compression.Compressors;
using SixLabors.ImageSharp.Memory;
using Xunit;

namespace SixLabors.ImageSharp.Tests.Formats.Tiff.Compression
{
    [Trait("Format", "Tiff")]
    public class CcittEncoderSecurityTests
    {
        [Theory]
        [InlineData(false, 1, 1)]
        [InlineData(true, 1, 1)]
        [InlineData(false, 1, 32)]
        [InlineData(true, 1, 32)]
        [InlineData(false, 17, 9)]
        [InlineData(true, 17, 9)]
        [InlineData(false, 257, 16)]
        [InlineData(true, 257, 16)]
        public void Compress_AlternatingPixels(bool group4, int width, int height)
        {
            using var output = new MemoryStream();
            using TiffCcittCompressor compressor = Create(group4, output, width);
            compressor.Initialize(height);
            byte[] pixels = new byte[width * height];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = (byte)((i % 2) * 255);
            }

            compressor.CompressStrip(pixels, height);
            Assert.True(output.Length > 0);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Compress_RejectsNonBilevelPixels(bool group4)
        {
            using var output = new MemoryStream();
            using TiffCcittCompressor compressor = Create(group4, output, 1);
            compressor.Initialize(1);
            Assert.Throws<ArgumentException>(() => compressor.CompressStrip(new byte[] { 127 }, 1));
            Assert.Equal(0L, output.Length);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Initialize_RejectsOverflow(bool group4)
        {
            using var output = new MemoryStream();
            using TiffCcittCompressor compressor = Create(group4, output, 16);
            Assert.Throws<ArgumentOutOfRangeException>(() => compressor.Initialize(int.MaxValue));
        }

        private static TiffCcittCompressor Create(bool group4, Stream output, int width)
        {
            MemoryAllocator allocator = MemoryAllocator.Create();
            return group4
                ? (TiffCcittCompressor)new T6BitCompressor(output, allocator, width, 1)
                : new T4BitCompressor(output, allocator, width, 1);
        }
    }
}
