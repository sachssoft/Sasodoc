namespace Sachssoft.Sasodoc.Tests
{
    /// <summary>
    /// Defines flags for testing enumeration name conversion and escaping.
    /// </summary>
    [Flags]
    internal enum TestAccess : byte
    {
        /// <summary>
        /// Represents no access.
        /// </summary>
        None = 0,

        /// <summary>
        /// Represents read access.
        /// </summary>
        ReadAccess = 1,

        /// <summary>
        /// Represents write access.
        /// </summary>
        WriteAccess = 2,

        /// <summary>
        /// Represents execute access.
        /// </summary>
        ExecuteAccess = 4,

        /// <summary>
        /// Represents an alias for read access.
        /// </summary>
        ReadPermission = ReadAccess
    }
}
