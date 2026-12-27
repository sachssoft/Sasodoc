using Sachssoft.Documents.Naming;

namespace Sachssoft.Sasodoc.Tests
{
    /// <summary>
    /// Provides a naming convention that intentionally produces ambiguous names.
    /// </summary>
    internal sealed class CollisionNamingCase : INamingConvention
    {
        /// <summary>
        /// Gets the supported special characters.
        /// </summary>
        public string? SpecialCharacters => null;

        /// <summary>
        /// Converts all non-null names to the same representation.
        /// </summary>
        /// <param name="value">The original name.</param>
        /// <param name="options">The naming options.</param>
        /// <returns>The converted name.</returns>
        public string? Convert(string? value, NamingOptions? options)
        {
            return value is null ? null : "collision";
        }
    }
}
