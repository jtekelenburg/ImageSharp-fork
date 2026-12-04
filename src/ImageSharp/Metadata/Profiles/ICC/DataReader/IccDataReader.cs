// Copyright (c) Six Labors.
// Licensed under the Apache License, Version 2.0.

using System;

namespace SixLabors.ImageSharp.Metadata.Profiles.Icc
{
    /// <summary>
    /// Provides methods to read ICC data types
    /// </summary>
    internal sealed partial class IccDataReader
    {
        /// <summary>
        /// The data that is read
        /// </summary>
        private readonly byte[] data;

        /// <summary>
        /// The current reading position
        /// </summary>
        private int currentIndex;

        private readonly ParseBudget budget;

        /// <summary>
        /// Initializes a new instance of the <see cref="IccDataReader"/> class.
        /// </summary>
        /// <param name="data">The data to read</param>
        public IccDataReader(byte[] data)
        {
            this.data = data ?? throw new ArgumentNullException(nameof(data));
            this.budget = new ParseBudget(Math.Min(256L * 1024 * 1024, Math.Max(1024L * 1024, (long)data.Length * 32)));
        }

        private IccDataReader(byte[] data, ParseBudget budget)
        {
            this.data = data;
            this.budget = budget;
        }

        private void ChargeBudget(long bytes)
        {
            if (bytes < 0 || bytes > this.budget.Remaining)
            {
                throw new InvalidIccProfileException("ICC parsing budget exceeded.");
            }

            this.budget.Remaining -= bytes;
        }

        private sealed class ParseBudget
        {
            public ParseBudget(long remaining) => this.Remaining = remaining;

            public long Remaining { get; set; }
        }

        /// <summary>
        /// Gets the length in bytes of the raw data
        /// </summary>
        public int DataLength => this.data.Length;

        /// <summary>
        /// Sets the reading position to the given value
        /// </summary>
        /// <param name="index">The new index position</param>
        public void SetIndex(int index)
        {
            this.currentIndex = Numerics.Clamp(index, 0, this.data.Length);
        }

        /// <summary>
        /// Returns the current <see cref="currentIndex"/> without increment and adds the given increment
        /// </summary>
        /// <param name="increment">The value to increment <see cref="currentIndex"/></param>
        /// <returns>The current <see cref="currentIndex"/> without the increment</returns>
        private int AddIndex(int increment)
        {
            if (increment < 0 || this.currentIndex < 0 ||
                this.currentIndex > this.data.Length ||
                increment > this.data.Length - this.currentIndex)
            {
                throw new InvalidIccProfileException("ICC read exceeds available data.");
            }

            int tmp = this.currentIndex;
            this.currentIndex += increment;
            return tmp;
        }

        /// <summary>
        /// Calculates the 4 byte padding and adds it to the <see cref="currentIndex"/> variable
        /// </summary>
        private void AddPadding()
        {
            this.AddIndex(this.CalcPadding());
        }

        /// <summary>
        /// Calculates the 4 byte padding
        /// </summary>
        /// <returns>the number of bytes to pad</returns>
        private int CalcPadding()
        {
            int p = 4 - (this.currentIndex % 4);
            return p >= 4 ? 0 : p;
        }

        /// <summary>
        /// Gets the bit value at a specified position
        /// </summary>
        /// <param name="value">The value from where the bit will be extracted</param>
        /// <param name="position">Position of the bit. Zero based index from left to right.</param>
        /// <returns>The bit value at specified position</returns>
        private bool GetBit(byte value, int position)
        {
            return ((value >> (7 - position)) & 1) == 1;
        }
    }
}
