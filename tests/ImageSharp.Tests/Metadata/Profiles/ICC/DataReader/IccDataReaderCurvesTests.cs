// Copyright (c) Six Labors.
// Licensed under the Apache License, Version 2.0.

using SixLabors.ImageSharp.Metadata.Profiles.Icc;
using Xunit;

namespace SixLabors.ImageSharp.Tests.Metadata.Profiles.ICC.DataReader
{
    [Trait("Profile", "Icc")]
    public class IccDataReaderCurvesTests
    {
        [Theory]
        [MemberData(nameof(IccTestDataCurves.OneDimensionalCurveTestData), MemberType = typeof(IccTestDataCurves))]
        internal void ReadOneDimensionalCurve(byte[] data, IccOneDimensionalCurve expected)
        {
            IccDataReader reader = CreateReader(data);

            IccOneDimensionalCurve output = reader.ReadOneDimensionalCurve();

            Assert.Equal(expected, output);
        }

        [Theory]
        [MemberData(nameof(IccTestDataCurves.ResponseCurveTestData), MemberType = typeof(IccTestDataCurves))]
        internal void ReadResponseCurve(byte[] data, IccResponseCurve expected, int channelCount)
        {
            IccDataReader reader = CreateReader(data);

            IccResponseCurve output = reader.ReadResponseCurve(channelCount);

            Assert.Equal(expected, output);
        }

        [Fact]
        public void ReadResponseCurveRejectsTruncationBeforeReadingFirstMeasurement()
        {
            byte[] complete = IccTestDataCurves.Response_Grad;
            byte[] truncated = new byte[complete.Length - 1];
            System.Array.Copy(complete, truncated, truncated.Length);
            IccDataReader reader = CreateReader(truncated);

            Assert.Throws<InvalidIccProfileException>(() => reader.ReadResponseCurve(3));
            Assert.Equal(IccTestDataNonPrimitives.ResponseNumber_1, reader.ReadBytes(6));
        }

        [Theory]
        [MemberData(nameof(IccTestDataCurves.ParametricCurveTestData), MemberType = typeof(IccTestDataCurves))]
        internal void ReadParametricCurve(byte[] data, IccParametricCurve expected)
        {
            IccDataReader reader = CreateReader(data);

            IccParametricCurve output = reader.ReadParametricCurve();

            Assert.Equal(expected, output);
        }

        [Theory]
        [MemberData(nameof(IccTestDataCurves.CurveSegmentTestData), MemberType = typeof(IccTestDataCurves))]
        internal void ReadCurveSegment(byte[] data, IccCurveSegment expected)
        {
            IccDataReader reader = CreateReader(data);

            IccCurveSegment output = reader.ReadCurveSegment();

            Assert.Equal(expected, output);
        }

        [Theory]
        [MemberData(nameof(IccTestDataCurves.FormulaCurveSegmentTestData), MemberType = typeof(IccTestDataCurves))]
        internal void ReadFormulaCurveElement(byte[] data, IccFormulaCurveElement expected)
        {
            IccDataReader reader = CreateReader(data);

            IccFormulaCurveElement output = reader.ReadFormulaCurveElement();

            Assert.Equal(expected, output);
        }

        [Theory]
        [MemberData(nameof(IccTestDataCurves.SampledCurveSegmentTestData), MemberType = typeof(IccTestDataCurves))]
        internal void ReadSampledCurveElement(byte[] data, IccSampledCurveElement expected)
        {
            IccDataReader reader = CreateReader(data);

            IccSampledCurveElement output = reader.ReadSampledCurveElement();

            Assert.Equal(expected, output);
        }

        private static IccDataReader CreateReader(byte[] data)
        {
            return new IccDataReader(data);
        }
    }
}
