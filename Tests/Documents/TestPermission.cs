namespace Sachssoft.Sasodoc.Tests
{
    /// <summary>
    /// Defines enumeration values for TestPermission regression tests.
    /// </summary>
    [Flags]
    internal enum TestPermission : byte
    {
        /// <summary>
        /// Grants no permissions.
        /// </summary>
        None = 0,

        /// <summary>
        /// Grants read permission.
        /// </summary>
        Read = 1,

        /// <summary>
        /// Grants write permission.
        /// </summary>
        Write = 2,

        /// <summary>
        /// Grants execute permission.
        /// </summary>
        Execute = 4,

    }
}