using Sachssoft.Documents.Naming;

namespace Sachssoft.Sasodoc.Tests
{
    /// <summary>
    /// Produces a specified enumeration representation for parser tests.
    /// </summary>
    internal sealed class RawEnumNamingCase : INamingConvention
    {
        /// <summary>
        /// The enumeration representation to produce.
        /// </summary>
        private readonly string _value;

        /// <summary>
        /// Initializes a new instance of the naming convention.
        /// </summary>
        /// <param name="value">The enumeration representation.</param>
        public RawEnumNamingCase(string value)
        {
            _value = value;
        }

        /// <inheritdoc/>
        public string? SpecialCharacters => null;

        /// <inheritdoc/>
        public string? Convert(string? value, NamingOptions? options)
        {
            return value == "Active" ? _value : value;
        }
    }
}