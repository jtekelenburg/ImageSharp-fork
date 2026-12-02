// Copyright (c) Six Labors.
// Licensed under the Apache License, Version 2.0.

using System;
using System.Reflection;
using SixLabors.ImageSharp.Formats.Bmp;
using Xunit;

namespace SixLabors.ImageSharp.Tests.Formats.Bmp
{
    public class BmpRleBufferSecurityTests
    {
        private static readonly MethodInfo ValidateLength = typeof(BmpDecoderCore).GetMethod("GetRleBufferLength", BindingFlags.NonPublic | BindingFlags.Static);

        [Theory]
        [InlineData(1, 1, 1, 1)]
        [InlineData(640, 480, 3, 921600)]
        [InlineData(int.MaxValue, 1, 1, int.MaxValue)]
        public void ValidDimensionsReturnExactLength(int width, int height, int components, int expected)
        {
            Assert.Equal(expected, (int)ValidateLength.Invoke(null, new object[] { width, height, components }));
        }

        [Theory]
        [InlineData(0, 1, 1)]
        [InlineData(1, 0, 1)]
        [InlineData(-1, 1, 1)]
        [InlineData(1, -1, 1)]
        [InlineData(1, 1, 0)]
        [InlineData(1, 1, -1)]
        [InlineData(65536, 65536, 1)]
        [InlineData(int.MaxValue, 1, 3)]
        [InlineData(int.MaxValue, int.MaxValue, 3)]
        public void InvalidDimensionsAreRejected(int width, int height, int components)
        {
            TargetInvocationException exception = Assert.Throws<TargetInvocationException>(() => ValidateLength.Invoke(null, new object[] { width, height, components }));
            Assert.IsType<InvalidImageContentException>(exception.InnerException);
        }
    }
}
