using Sachssoft.Documents;
using System.Globalization;

namespace Sachssoft.Sasodoc.Tests
{
    /// <summary>Converts a test value using invariant culture.</summary>
    internal sealed class ProbeConverter : IValueConverter
    {
        /// <inheritdoc/>
        public string? ConvertTo(object? value, Type targetType, object? parameter = null, CultureInfo? culture = null) => value is ProbeDefinition probe ? probe.Value.ToString(CultureInfo.InvariantCulture) : null;

        /// <inheritdoc/>
        public object? ConvertFrom(string? value, Type targetType, object? parameter = null, CultureInfo? culture = null) => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result) ? new ProbeDefinition { Value = result } : null;
    }
}