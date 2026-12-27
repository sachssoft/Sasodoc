namespace Sachssoft.Sasodoc.Tests
{
    /// <summary>
    /// Defines enumeration values for TestUnsigned regression tests.
    /// </summary>
    internal enum TestUnsigned : ulong
    {
        /// <summary>
        /// Represents the minimum value.
        /// </summary>
        None = 0,

        /// <summary>
        /// Represents the highest individual bit.
        /// </summary>
        High = 9223372036854775808UL,

        /// <summary>
        /// Represents the maximum value.
        /// </summary>
        Maximum = ulong.MaxValue,

    }
}