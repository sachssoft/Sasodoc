using Sachssoft.Documents;

namespace Sachssoft.Sasodoc.Tests
{
    /// <summary>
    /// Verifies scalar roundtrip behavior across document formats.
    /// </summary>
    internal static class ScalarTests
    {
        /// <summary>
        /// Gets the number of successful test cases.
        /// </summary>
        public static int Passed { get; private set; }

        /// <summary>
        /// Gets the number of failed test cases.
        /// </summary>
        public static int Failed { get; private set; }

        /// <summary>
        /// Executes all scalar roundtrip test cases.
        /// </summary>
        /// <param name="factory">The document formatter factory.</param>
        public static void Run(Func<IDocumentFormatter> factory)
        {
            RunCase<bool>(factory, "Boolean.1", true, static (w, v) => w.WriteBoolean("value", v), static r => r.ReadBoolean("value"));
            RunCase<bool>(factory, "Boolean.2", false, static (w, v) => w.WriteBoolean("value", v), static r => r.ReadBoolean("value"));
            RunCase<byte>(factory, "Byte.1", byte.MinValue, static (w, v) => w.WriteByte("value", v), static r => r.ReadByte("value"));
            RunCase<byte>(factory, "Byte.2", byte.MaxValue, static (w, v) => w.WriteByte("value", v), static r => r.ReadByte("value"));
            RunCase<sbyte>(factory, "SByte.1", sbyte.MinValue, static (w, v) => w.WriteSByte("value", v), static r => r.ReadSByte("value"));
            RunCase<sbyte>(factory, "SByte.2", sbyte.MaxValue, static (w, v) => w.WriteSByte("value", v), static r => r.ReadSByte("value"));
            RunCase<short>(factory, "Int16.1", short.MinValue, static (w, v) => w.WriteInt16("value", v), static r => r.ReadInt16("value"));
            RunCase<short>(factory, "Int16.2", short.MaxValue, static (w, v) => w.WriteInt16("value", v), static r => r.ReadInt16("value"));
            RunCase<ushort>(factory, "UInt16.1", ushort.MinValue, static (w, v) => w.WriteUInt16("value", v), static r => r.ReadUInt16("value"));
            RunCase<ushort>(factory, "UInt16.2", ushort.MaxValue, static (w, v) => w.WriteUInt16("value", v), static r => r.ReadUInt16("value"));
            RunCase<int>(factory, "Int32.1", int.MinValue, static (w, v) => w.WriteInt32("value", v), static r => r.ReadInt32("value"));
            RunCase<int>(factory, "Int32.2", 0, static (w, v) => w.WriteInt32("value", v), static r => r.ReadInt32("value"));
            RunCase<int>(factory, "Int32.3", int.MaxValue, static (w, v) => w.WriteInt32("value", v), static r => r.ReadInt32("value"));
            RunCase<uint>(factory, "UInt32.1", uint.MinValue, static (w, v) => w.WriteUInt32("value", v), static r => r.ReadUInt32("value"));
            RunCase<uint>(factory, "UInt32.2", uint.MaxValue, static (w, v) => w.WriteUInt32("value", v), static r => r.ReadUInt32("value"));
            RunCase<long>(factory, "Int64.1", long.MinValue, static (w, v) => w.WriteInt64("value", v), static r => r.ReadInt64("value"));
            RunCase<long>(factory, "Int64.2", long.MaxValue, static (w, v) => w.WriteInt64("value", v), static r => r.ReadInt64("value"));
            RunCase<ulong>(factory, "UInt64.1", ulong.MinValue, static (w, v) => w.WriteUInt64("value", v), static r => r.ReadUInt64("value"));
            RunCase<ulong>(factory, "UInt64.2", ulong.MaxValue, static (w, v) => w.WriteUInt64("value", v), static r => r.ReadUInt64("value"));
            RunCase<float>(factory, "Single.1", float.MinValue, static (w, v) => w.WriteSingle("value", v), static r => r.ReadSingle("value"));
            RunCase<float>(factory, "Single.2", float.MaxValue, static (w, v) => w.WriteSingle("value", v), static r => r.ReadSingle("value"));
            RunCase<float>(factory, "Single.3", float.Epsilon, static (w, v) => w.WriteSingle("value", v), static r => r.ReadSingle("value"));
            RunCase<float>(factory, "Single.4", 1.234567f, static (w, v) => w.WriteSingle("value", v), static r => r.ReadSingle("value"));
            RunCase<double>(factory, "Double.1", double.MinValue, static (w, v) => w.WriteDouble("value", v), static r => r.ReadDouble("value"));
            RunCase<double>(factory, "Double.2", double.MaxValue, static (w, v) => w.WriteDouble("value", v), static r => r.ReadDouble("value"));
            RunCase<double>(factory, "Double.3", double.Epsilon, static (w, v) => w.WriteDouble("value", v), static r => r.ReadDouble("value"));
            RunCase<double>(factory, "Double.4", 1.23456789012345d, static (w, v) => w.WriteDouble("value", v), static r => r.ReadDouble("value"));
            RunCase<decimal>(factory, "Decimal.1", decimal.MinValue, static (w, v) => w.WriteDecimal("value", v), static r => r.ReadDecimal("value"));
            RunCase<decimal>(factory, "Decimal.2", decimal.MaxValue, static (w, v) => w.WriteDecimal("value", v), static r => r.ReadDecimal("value"));
            RunCase<decimal>(factory, "Decimal.3", 0.1234567890123456789012345678m, static (w, v) => w.WriteDecimal("value", v), static r => r.ReadDecimal("value"));
            RunCase<char>(factory, "Char.1", 'A', static (w, v) => w.WriteChar("value", v), static r => r.ReadChar("value"));
            RunCase<char>(factory, "Char.2", '\u00E4', static (w, v) => w.WriteChar("value", v), static r => r.ReadChar("value"));
            RunCase<char>(factory, "Char.3", '\u4E2D', static (w, v) => w.WriteChar("value", v), static r => r.ReadChar("value"));
            RunCase<string?>(factory, "String.1", "", static (w, v) => w.WriteString("value", v), static r => r.ReadString("value"));
            RunCase<string?>(factory, "String.2", "Hello World", static (w, v) => w.WriteString("value", v), static r => r.ReadString("value"));
            RunCase<string?>(factory, "String.3", "\u00C4\u00D6\u00DC\u00DF", static (w, v) => w.WriteString("value", v), static r => r.ReadString("value"));
            RunCase<string?>(factory, "String.4", "\u041F\u0440\u0438\u0432\u0435\u0442", static (w, v) => w.WriteString("value", v), static r => r.ReadString("value"));
            RunCase<string?>(factory, "String.5", "\U0001F600", static (w, v) => w.WriteString("value", v), static r => r.ReadString("value"));
            RunCase<string?>(factory, "String.6", "  spaces  ", static (w, v) => w.WriteString("value", v), static r => r.ReadString("value"));
            RunCase<string?>(factory, "String.7", "a,b;c=d#e", static (w, v) => w.WriteString("value", v), static r => r.ReadString("value"));
            RunCase<string?>(factory, "String.8", "line1\nline2", static (w, v) => w.WriteString("value", v), static r => r.ReadString("value"));
            RunCase<string?>(factory, "String.9", "a\"b\\c", static (w, v) => w.WriteString("value", v), static r => r.ReadString("value"));
            RunCase<TimeSpan>(factory, "TimeSpan.1", TimeSpan.Zero, static (w, v) => w.WriteTimeSpan("value", v), static r => r.ReadTimeSpan("value"));
            RunCase<TimeSpan>(factory, "TimeSpan.2", TimeSpan.MinValue, static (w, v) => w.WriteTimeSpan("value", v), static r => r.ReadTimeSpan("value"));
            RunCase<TimeSpan>(factory, "TimeSpan.3", TimeSpan.MaxValue, static (w, v) => w.WriteTimeSpan("value", v), static r => r.ReadTimeSpan("value"));
            RunCase<TimeSpan>(factory, "TimeSpan.4", TimeSpan.FromTicks(1234567), static (w, v) => w.WriteTimeSpan("value", v), static r => r.ReadTimeSpan("value"));
            RunCase<DateTime>(factory, "DateTime.1", DateTime.MinValue, static (w, v) => w.WriteDateTime("value", v), static r => r.ReadDateTime("value"));
            RunCase<DateTime>(factory, "DateTime.2", DateTime.MaxValue, static (w, v) => w.WriteDateTime("value", v), static r => r.ReadDateTime("value"));
            RunCase<DateTime>(factory, "DateTime.3", new DateTime(2026, 12, 27, 12, 30, 45, DateTimeKind.Utc).AddTicks(1234567), static (w, v) => w.WriteDateTime("value", v), static r => r.ReadDateTime("value"));
            RunCase<Guid>(factory, "Guid.1", Guid.Empty, static (w, v) => w.WriteGuid("value", v), static r => r.ReadGuid("value"));
            RunCase<Guid>(factory, "Guid.2", new Guid("12345678-1234-5678-90ab-1234567890ab"), static (w, v) => w.WriteGuid("value", v), static r => r.ReadGuid("value"));
        }

        /// <summary>
        /// Writes and reads an individual scalar value.
        /// </summary>
        /// <typeparam name="T">The scalar value type.</typeparam>
        /// <param name="factory">The document formatter factory.</param>
        /// <param name="name">The test case name.</param>
        /// <param name="expected">The expected scalar value.</param>
        /// <param name="write">The callback that writes the value.</param>
        /// <param name="read">The callback that reads the value.</param>
        private static void RunCase<T>(Func<IDocumentFormatter> factory, string name, T expected, Action<FormatWriterBase, T> write, Func<FormatReaderBase, T> read)
        {
            try
            {
                var source = factory();
                write(source.Writer, expected);

                using var stream = new MemoryStream();
                source.SaveTo(stream);
                stream.Position = 0;

                var destination = factory();
                destination.LoadFrom(stream);

                var actual = read(destination.Reader);

                if (!EqualityComparer<T>.Default.Equals(expected, actual))
                    throw new InvalidOperationException($"Expected: [{expected}], actual: [{actual}]");

                Passed++;
                Console.WriteLine($"PASS | {name}");
            }
            catch (Exception exception)
            {
                Failed++;
                Console.WriteLine($"FAIL | {name} | {exception.Message}");
            }
        }
    }
}