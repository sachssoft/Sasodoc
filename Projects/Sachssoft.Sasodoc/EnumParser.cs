using System;
using System.Collections.Generic;
using System.Text;

namespace Sachssoft.Documents
{
    /// <summary>
    /// Provides internal conversion and parsing of enumeration values.
    /// </summary>
    internal static class EnumParser
    {
        /// <summary>
        /// Converts an enumeration value using the configured field naming convention.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="value">The enumeration value.</param>
        /// <param name="convertFieldName">The configured field naming conversion.</param>
        /// <param name="options">The configured formatting options.</param>
        /// <returns>The serialized enumeration representation.</returns>
        internal static string ConvertEnumValue<TEnum>(TEnum value, Func<string, string> convertFieldName, FormatOptions? options) where TEnum : struct, Enum
        {
            var name = value.ToString();
            var names = CreateNameMap<TEnum>(convertFieldName, options);

            if (!typeof(TEnum).IsDefined(typeof(FlagsAttribute), false))
            {
                return convertFieldName(name);
            }

            var separator = GetSeparator(options);
            var delimiter = GetDelimiter(separator, options);

            var parts = name.Split(',', StringSplitOptions.TrimEntries);

            for (int i = 0; i < parts.Length; i++)
            {
                var converted = convertFieldName(parts[i]);

                if (names.TryGetValue(converted, out var original) &&
                    Enum.TryParse<TEnum>(parts[i], out var expected) &&
                    !EqualityComparer<TEnum>.Default.Equals(Enum.Parse<TEnum>(original), expected))
                {
                    throw new InvalidOperationException($"Ambiguous enumeration name '{converted}'.");
                }

                parts[i] = EscapeName(converted, delimiter);
            }

            return string.Join(separator, parts);
        }

        /// <summary>
        /// Resolves an enumeration value using the configured field naming convention.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="value">The serialized enumeration representation.</param>
        /// <param name="convertFieldName">The configured field naming conversion.</param>
        /// <param name="options">The configured formatting options.</param>
        /// <param name="result">The resolved enumeration value.</param>
        /// <returns>Whether the enumeration value was resolved successfully.</returns>
        internal static bool TryConvertEnumValue<TEnum>(string value, Func<string, string> convertFieldName, FormatOptions? options, out TEnum result) where TEnum : struct, Enum
        {
            result = default;
            var names = CreateNameMap<TEnum>(convertFieldName, options);

            if (!typeof(TEnum).IsDefined(typeof(FlagsAttribute), false))
            {
                return names.TryGetValue(value, out var name) && Enum.TryParse(name, out result);
            }

            var separator = GetSeparator(options);
            var delimiter = GetDelimiter(separator, options);
            bool trim = options?.TrimEnumFlags != false;

            if (TrySplitNames(value, delimiter, trim, out var parts))
            {
                bool resolved = true;

                for (int i = 0; i < parts.Count; i++)
                {
                    if (!names.TryGetValue(parts[i], out var original))
                    {
                        resolved = false;
                        break;
                    }

                    parts[i] = original;
                }

                if (resolved && Enum.TryParse(string.Join(", ", parts), out result))
                {
                    return true;
                }
            }

            // Preserve previously serialized individual enumeration names.
            return names.TryGetValue(value, out var legacyName) && Enum.TryParse(legacyName, out result);
        }

        /// <summary>
        /// Creates a mapping between serialized names and declared enumeration names.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="convertFieldName">The configured field naming conversion.</param>
        /// <param name="options">The configured formatting options.</param>
        /// <returns>The mapping of serialized enumeration names.</returns>
        /// <exception cref="InvalidOperationException">Thrown when different enumeration values produce the same serialized name.</exception>
        private static Dictionary<string, string> CreateNameMap<TEnum>(Func<string, string> convertFieldName, FormatOptions? options) where TEnum : struct, Enum
        {
            var comparer = options?.IgnoreEnumCase == true ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
            var names = new Dictionary<string, string>(comparer);

            foreach (var name in Enum.GetNames<TEnum>())
            {
                var converted = convertFieldName(name);

                if (names.TryGetValue(converted, out var existing))
                {
                    if (!EqualityComparer<TEnum>.Default.Equals(Enum.Parse<TEnum>(existing), Enum.Parse<TEnum>(name)))
                    {
                        throw new InvalidOperationException($"Ambiguous enumeration name '{converted}' in '{typeof(TEnum).Name}'.");
                    }

                    continue;
                }

                names.Add(converted, name);
            }

            return names;
        }

        /// <summary>
        /// Escapes an enumeration name when it contains parser control characters.
        /// </summary>
        /// <param name="name">The converted enumeration name.</param>
        /// <param name="delimiter">The effective parser delimiter.</param>
        /// <returns>The escaped enumeration name.</returns>
        private static string EscapeName(string name, string delimiter)
        {
            if (name.Length == 0 || name.Contains('"') ||
                name.IndexOfAny(delimiter.ToCharArray()) >= 0 ||
                !string.Equals(name, name.Trim(), StringComparison.Ordinal))
            {
                return "\"" + name.Replace("\"", "\"\"") + "\"";
            }

            return name;
        }

        /// <summary>
        /// Gets the effective delimiter used when parsing enumeration flags.
        /// </summary>
        /// <param name="separator">The configured separator.</param>
        /// <param name="options">The configured formatting options.</param>
        /// <returns>The effective parser delimiter.</returns>
        private static string GetDelimiter(string separator, FormatOptions? options)
        {
            return options?.TrimEnumFlags != false && !string.IsNullOrWhiteSpace(separator)
                ? separator.Trim()
                : separator;
        }

        /// <summary>
        /// Gets the configured separator for combined enumeration flags.
        /// </summary>
        /// <param name="options">The configured formatting options.</param>
        /// <returns>The configured separator or the default separator.</returns>
        /// <exception cref="ArgumentException">Thrown when the separator is empty or contains quotation marks.</exception>
        private static string GetSeparator(FormatOptions? options)
        {
            var separator = options?.EnumFlagsSeparator ?? ", ";

            if (separator.Length == 0 || separator.Contains('"'))
            {
                throw new ArgumentException("Enumeration flag separator must not be empty or contain quotation marks.");
            }

            return separator;
        }

        /// <summary>
        /// Splits serialized enumeration names while respecting quoted names.
        /// </summary>
        /// <param name="value">The serialized enumeration representation.</param>
        /// <param name="delimiter">The effective parser delimiter.</param>
        /// <param name="trim">Whether surrounding whitespace is ignored.</param>
        /// <param name="parts">The parsed enumeration names.</param>
        /// <returns>Whether the representation was parsed successfully.</returns>
        private static bool TrySplitNames(string value, string delimiter, bool trim, out List<string> parts)
        {
            parts = new List<string>();
            var buffer = new StringBuilder();
            bool quoted = false;
            bool closed = false;
            bool escaped = false;

            for (int i = 0; i < value.Length; i++)
            {
                char character = value[i];

                if (quoted)
                {
                    if (character == '"')
                    {
                        if (i + 1 < value.Length && value[i + 1] == '"')
                        {
                            buffer.Append('"');
                            i++;
                        }
                        else
                        {
                            quoted = false;
                            closed = true;
                        }
                    }
                    else
                    {
                        buffer.Append(character);
                    }

                    continue;
                }

                if (value.AsSpan(i).StartsWith(delimiter.AsSpan(), StringComparison.Ordinal))
                {
                    parts.Add(trim && !escaped ? buffer.ToString().Trim() : buffer.ToString());
                    buffer.Clear();
                    closed = false;
                    escaped = false;
                    i += delimiter.Length - 1;
                    continue;
                }

                if (closed)
                {
                    if (!trim || !char.IsWhiteSpace(character))
                    {
                        return false;
                    }

                    continue;
                }

                if (character == '"')
                {
                    if (buffer.Length != 0 && (!trim || !string.IsNullOrWhiteSpace(buffer.ToString())))
                    {
                        return false;
                    }

                    buffer.Clear();
                    quoted = true;
                    escaped = true;
                    continue;
                }

                buffer.Append(character);
            }

            if (quoted)
            {
                return false;
            }

            parts.Add(trim && !escaped ? buffer.ToString().Trim() : buffer.ToString());
            return true;
        }
    }
}
