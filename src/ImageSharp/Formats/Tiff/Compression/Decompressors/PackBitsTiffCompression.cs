// Copyright (c) Six Labors.
// Licensed under the Apache License, Version 2.0.

using System;
using System.Buffers;
using SixLabors.ImageSharp.IO;
using SixLabors.ImageSharp.Memory;

namespace SixLabors.ImageSharp.Formats.Tiff.Compression.Decompressors
{
    /// <summary>
    /// Class to handle cases where TIFF image data is compressed using PackBits compression.
    /// </summary>
    internal sealed class PackBitsTiffCompression : TiffBaseDecompressor
    {
        private IMemoryOwner<byte> compressedDataMemory;

        /// <summary>
        /// Initializes a new instance of the <see cref="PackBitsTiffCompression" /> class.
        /// </summary>
        /// <param name="memoryAllocator">The memoryAllocator to use for buffer allocations.</param>
        /// <param name="width">The width of the image.</param>
        /// <param name="bitsPerPixel">The number of bits per pixel.</param>
        public PackBitsTiffCompression(MemoryAllocator memoryAllocator, int width, int bitsPerPixel)
                : base(memoryAllocator, width, bitsPerPixel)
        {
        }

        /// <inheritdoc/>
        protected override void Decompress(BufferedReadStream stream, int byteCount, int stripHeight, Span<byte> buffer)
        {
            if (byteCount == 0 && buffer.IsEmpty)
            {
                return;
            }

            if (byteCount <= 0 || byteCount > stream.Length - stream.Position)
            {
                TiffThrowHelper.ThrowImageFormatException("Invalid TIFF PackBits strip length");
            }

            if (this.compressedDataMemory == null)
            {
                this.compressedDataMemory = this.Allocator.Allocate<byte>(byteCount);
            }
            else if (this.compressedDataMemory.Length() < byteCount)
            {
                this.compressedDataMemory.Dispose();
                this.compressedDataMemory = null;
                this.compressedDataMemory = this.Allocator.Allocate<byte>(byteCount);
            }

            Span<byte> compressedData = this.compressedDataMemory.GetSpan().Slice(0, byteCount);

            int totalRead = 0;
            while (totalRead < byteCount)
            {
                int read = stream.Read(compressedData.Slice(totalRead));
                if (read <= 0)
                {
                    TiffThrowHelper.ThrowImageFormatException("Truncated TIFF PackBits strip");
                }

                totalRead += read;
            }
            int compressedOffset = 0;
            int decompressedOffset = 0;

            while (compressedOffset < byteCount)
            {
                byte headerByte = compressedData[compressedOffset];

                if (headerByte <= 127)
                {
                    int literalOffset = compressedOffset + 1;
                    int literalLength = compressedData[compressedOffset] + 1;

                    if (literalLength > byteCount - literalOffset || literalLength > buffer.Length - decompressedOffset)
                    {
                        TiffThrowHelper.ThrowImageFormatException("Tiff packbits compression error: not enough data.");
                    }

                    compressedData.Slice(literalOffset, literalLength).CopyTo(buffer.Slice(decompressedOffset));

                    compressedOffset += literalLength + 1;
                    decompressedOffset += literalLength;
                }
                else if (headerByte == 0x80)
                {
                    compressedOffset += 1;
                }
                else
                {
                    int repeatLength = 257 - headerByte;
                    if (byteCount - compressedOffset < 2 || repeatLength > buffer.Length - decompressedOffset)
                    {
                        TiffThrowHelper.ThrowImageFormatException("Invalid TIFF PackBits repeat run");
                    }

                    byte repeatData = compressedData[compressedOffset + 1];

                    ArrayCopyRepeat(repeatData, buffer, decompressedOffset, repeatLength);

                    compressedOffset += 2;
                    decompressedOffset += repeatLength;
                }
            }
        }

        private static void ArrayCopyRepeat(byte value, Span<byte> destinationArray, int destinationIndex, int length)
        {
            for (int i = 0; i < length; i++)
            {
                destinationArray[i + destinationIndex] = value;
            }
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing) => this.compressedDataMemory?.Dispose();
    }
}
