// Copyright (c) Six Labors.
// Licensed under the Apache License, Version 2.0.

using System;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Processing.Processors.Normalization;
using Xunit;

namespace SixLabors.ImageSharp.Tests.Processing.Normalization
{
    [Trait("Category", "Processors")]
    public class HistogramSecurityTests
    {
        [Theory]
        [InlineData(-1, 0)]
        [InlineData(int.MaxValue, 1)]
        public void Cdf_RejectsInvalidCounts(int first, int second)
        {
            using var image = new Image<Rgba32>(1, 1);
            using var processor = Create(image);
            int[] histogram = { first, second, 0, 0 };
            int[] cdf = new int[4];
            Assert.Throws<InvalidOperationException>(() =>
                processor.CalculateCdf(ref cdf[0], ref histogram[0], 3));
        }

        [Fact]
        public void Cdf_AcceptsMaximumCount()
        {
            using var image = new Image<Rgba32>(1, 1);
            using var processor = Create(image);
            int[] histogram = { 1, int.MaxValue - 1, 0, 0 };
            int[] cdf = new int[4];
            Assert.Equal(1, processor.CalculateCdf(ref cdf[0], ref histogram[0], 3));
            Assert.Equal(int.MaxValue - 1, cdf[3]);
        }

        [Fact]
        public void Clip_ConservesMaximumCount()
        {
            using var image = new Image<Rgba32>(1, 1);
            using var processor = Create(image);
            int[] histogram = { int.MaxValue, 0, 0, 0 };
            processor.ClipHistogram(histogram, 2);
            Assert.Equal((long)int.MaxValue,
                (long)histogram[0] + histogram[1] + histogram[2] + histogram[3]);
        }

        [Fact]
        public void Clip_RejectsWrongLength()
        {
            using var image = new Image<Rgba32>(1, 1);
            using var processor = Create(image);
            Assert.Throws<ArgumentException>(() => processor.ClipHistogram(new int[3], 2));
        }

        [Theory]
        [InlineData(HistogramEqualizationMethod.Global, 1, 1)]
        [InlineData(HistogramEqualizationMethod.AdaptiveTileInterpolation, 1, 32)]
        [InlineData(HistogramEqualizationMethod.AdaptiveTileInterpolation, 32, 1)]
        [InlineData(HistogramEqualizationMethod.AdaptiveSlidingWindow, 1, 32)]
        [InlineData(HistogramEqualizationMethod.AdaptiveSlidingWindow, 32, 1)]
        public void Equalization_HandlesDegenerateGeometry(HistogramEqualizationMethod method, int width, int height)
        {
            var color = new Rgba32(80, 80, 80, 255);
            using var image = new Image<Rgba32>(width, height, color);
            image.Mutate(x => x.HistogramEqualization(new HistogramEqualizationOptions
            {
                Method = method,
                NumberOfTiles = 10,
                LuminanceLevels = 256,
                ClipHistogram = false
            }));
            Assert.Equal(color, image[0, 0]);
            Assert.Equal(color, image[width - 1, height - 1]);
        }

        private static GlobalHistogramEqualizationProcessor<Rgba32> Create(Image<Rgba32> image)
            => new GlobalHistogramEqualizationProcessor<Rgba32>(
                Configuration.Default, 4, true, 2, image, new Rectangle(0, 0, 1, 1));
    }
}
