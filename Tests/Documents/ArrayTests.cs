using Sachssoft.Documents;

namespace Sachssoft.Sasodoc.Tests
{
    /// <summary>
    /// Verifies array roundtrip and fallback behavior across document formats.
    /// </summary>
    internal static class ArrayTests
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
        /// Executes all array regression test cases.
        /// </summary>
        /// <param name="factory">The document formatter factory.</param>
        public static void Run(Func<IDocumentFormatter> factory)
        {
            RunCase<bool>(factory, "Boolean.Multiple", [true, false], static (w, v) => w.WriteBooleanArray("value", v), static (r, f) => r.ReadBooleanArray("value", f), false);
            RunCase<bool>(factory, "Boolean.Single", [true], static (w, v) => w.WriteBooleanArray("value", v), static (r, f) => r.ReadBooleanArray("value", f), false);
            RunCase<bool>(factory, "Boolean.Empty", [], static (w, v) => w.WriteBooleanArray("value", v), static (r, f) => r.ReadBooleanArray("value", f), false);
            RunCase<bool>(factory, "Boolean.Repeated", [true, true, true], static (w, v) => w.WriteBooleanArray("value", v), static (r, f) => r.ReadBooleanArray("value", f), false);
            RunCase<bool>(factory, "Boolean.Missing", [true, false], static (w, v) => w.WriteBooleanArray("value", v), static (r, f) => r.ReadBooleanArray("value", f), true);
            RunCase<byte>(factory, "Byte.Multiple", [byte.MinValue, byte.MaxValue], static (w, v) => w.WriteByteArray("value", v), static (r, f) => r.ReadByteArray("value", f), false);
            RunCase<byte>(factory, "Byte.Single", [byte.MinValue], static (w, v) => w.WriteByteArray("value", v), static (r, f) => r.ReadByteArray("value", f), false);
            RunCase<byte>(factory, "Byte.Empty", [], static (w, v) => w.WriteByteArray("value", v), static (r, f) => r.ReadByteArray("value", f), false);
            RunCase<byte>(factory, "Byte.Repeated", [byte.MinValue, byte.MinValue, byte.MinValue], static (w, v) => w.WriteByteArray("value", v), static (r, f) => r.ReadByteArray("value", f), false);
            RunCase<byte>(factory, "Byte.Missing", [byte.MinValue, byte.MaxValue], static (w, v) => w.WriteByteArray("value", v), static (r, f) => r.ReadByteArray("value", f), true);
            RunCase<sbyte>(factory, "SByte.Multiple", [sbyte.MinValue, sbyte.MaxValue], static (w, v) => w.WriteSByteArray("value", v), static (r, f) => r.ReadSByteArray("value", f), false);
            RunCase<sbyte>(factory, "SByte.Single", [sbyte.MinValue], static (w, v) => w.WriteSByteArray("value", v), static (r, f) => r.ReadSByteArray("value", f), false);
            RunCase<sbyte>(factory, "SByte.Empty", [], static (w, v) => w.WriteSByteArray("value", v), static (r, f) => r.ReadSByteArray("value", f), false);
            RunCase<sbyte>(factory, "SByte.Repeated", [sbyte.MinValue, sbyte.MinValue, sbyte.MinValue], static (w, v) => w.WriteSByteArray("value", v), static (r, f) => r.ReadSByteArray("value", f), false);
            RunCase<sbyte>(factory, "SByte.Missing", [sbyte.MinValue, sbyte.MaxValue], static (w, v) => w.WriteSByteArray("value", v), static (r, f) => r.ReadSByteArray("value", f), true);
            RunCase<short>(factory, "Int16.Multiple", [short.MinValue, short.MaxValue], static (w, v) => w.WriteInt16Array("value", v), static (r, f) => r.ReadInt16Array("value", f), false);
            RunCase<short>(factory, "Int16.Single", [short.MinValue], static (w, v) => w.WriteInt16Array("value", v), static (r, f) => r.ReadInt16Array("value", f), false);
            RunCase<short>(factory, "Int16.Empty", [], static (w, v) => w.WriteInt16Array("value", v), static (r, f) => r.ReadInt16Array("value", f), false);
            RunCase<short>(factory, "Int16.Repeated", [short.MinValue, short.MinValue, short.MinValue], static (w, v) => w.WriteInt16Array("value", v), static (r, f) => r.ReadInt16Array("value", f), false);
            RunCase<short>(factory, "Int16.Missing", [short.MinValue, short.MaxValue], static (w, v) => w.WriteInt16Array("value", v), static (r, f) => r.ReadInt16Array("value", f), true);
            RunCase<ushort>(factory, "UInt16.Multiple", [ushort.MinValue, ushort.MaxValue], static (w, v) => w.WriteUInt16Array("value", v), static (r, f) => r.ReadUInt16Array("value", f), false);
            RunCase<ushort>(factory, "UInt16.Single", [ushort.MinValue], static (w, v) => w.WriteUInt16Array("value", v), static (r, f) => r.ReadUInt16Array("value", f), false);
            RunCase<ushort>(factory, "UInt16.Empty", [], static (w, v) => w.WriteUInt16Array("value", v), static (r, f) => r.ReadUInt16Array("value", f), false);
            RunCase<ushort>(factory, "UInt16.Repeated", [ushort.MinValue, ushort.MinValue, ushort.MinValue], static (w, v) => w.WriteUInt16Array("value", v), static (r, f) => r.ReadUInt16Array("value", f), false);
            RunCase<ushort>(factory, "UInt16.Missing", [ushort.MinValue, ushort.MaxValue], static (w, v) => w.WriteUInt16Array("value", v), static (r, f) => r.ReadUInt16Array("value", f), true);
            RunCase<int>(factory, "Int32.Multiple", [int.MinValue, 0, int.MaxValue], static (w, v) => w.WriteInt32Array("value", v), static (r, f) => r.ReadInt32Array("value", f), false);
            RunCase<int>(factory, "Int32.Single", [int.MinValue], static (w, v) => w.WriteInt32Array("value", v), static (r, f) => r.ReadInt32Array("value", f), false);
            RunCase<int>(factory, "Int32.Empty", [], static (w, v) => w.WriteInt32Array("value", v), static (r, f) => r.ReadInt32Array("value", f), false);
            RunCase<int>(factory, "Int32.Repeated", [int.MinValue, int.MinValue, int.MinValue], static (w, v) => w.WriteInt32Array("value", v), static (r, f) => r.ReadInt32Array("value", f), false);
            RunCase<int>(factory, "Int32.Missing", [int.MinValue, 0, int.MaxValue], static (w, v) => w.WriteInt32Array("value", v), static (r, f) => r.ReadInt32Array("value", f), true);
            RunCase<uint>(factory, "UInt32.Multiple", [uint.MinValue, uint.MaxValue], static (w, v) => w.WriteUInt32Array("value", v), static (r, f) => r.ReadUInt32Array("value", f), false);
            RunCase<uint>(factory, "UInt32.Single", [uint.MinValue], static (w, v) => w.WriteUInt32Array("value", v), static (r, f) => r.ReadUInt32Array("value", f), false);
            RunCase<uint>(factory, "UInt32.Empty", [], static (w, v) => w.WriteUInt32Array("value", v), static (r, f) => r.ReadUInt32Array("value", f), false);
            RunCase<uint>(factory, "UInt32.Repeated", [uint.MinValue, uint.MinValue, uint.MinValue], static (w, v) => w.WriteUInt32Array("value", v), static (r, f) => r.ReadUInt32Array("value", f), false);
            RunCase<uint>(factory, "UInt32.Missing", [uint.MinValue, uint.MaxValue], static (w, v) => w.WriteUInt32Array("value", v), static (r, f) => r.ReadUInt32Array("value", f), true);
            RunCase<long>(factory, "Int64.Multiple", [long.MinValue, long.MaxValue], static (w, v) => w.WriteInt64Array("value", v), static (r, f) => r.ReadInt64Array("value", f), false);
            RunCase<long>(factory, "Int64.Single", [long.MinValue], static (w, v) => w.WriteInt64Array("value", v), static (r, f) => r.ReadInt64Array("value", f), false);
            RunCase<long>(factory, "Int64.Empty", [], static (w, v) => w.WriteInt64Array("value", v), static (r, f) => r.ReadInt64Array("value", f), false);
            RunCase<long>(factory, "Int64.Repeated", [long.MinValue, long.MinValue, long.MinValue], static (w, v) => w.WriteInt64Array("value", v), static (r, f) => r.ReadInt64Array("value", f), false);
            RunCase<long>(factory, "Int64.Missing", [long.MinValue, long.MaxValue], static (w, v) => w.WriteInt64Array("value", v), static (r, f) => r.ReadInt64Array("value", f), true);
            RunCase<ulong>(factory, "UInt64.Multiple", [ulong.MinValue, ulong.MaxValue], static (w, v) => w.WriteUInt64Array("value", v), static (r, f) => r.ReadUInt64Array("value", f), false);
            RunCase<ulong>(factory, "UInt64.Single", [ulong.MinValue], static (w, v) => w.WriteUInt64Array("value", v), static (r, f) => r.ReadUInt64Array("value", f), false);
            RunCase<ulong>(factory, "UInt64.Empty", [], static (w, v) => w.WriteUInt64Array("value", v), static (r, f) => r.ReadUInt64Array("value", f), false);
            RunCase<ulong>(factory, "UInt64.Repeated", [ulong.MinValue, ulong.MinValue, ulong.MinValue], static (w, v) => w.WriteUInt64Array("value", v), static (r, f) => r.ReadUInt64Array("value", f), false);
            RunCase<ulong>(factory, "UInt64.Missing", [ulong.MinValue, ulong.MaxValue], static (w, v) => w.WriteUInt64Array("value", v), static (r, f) => r.ReadUInt64Array("value", f), true);
            RunCase<float>(factory, "Single.Multiple", [float.MinValue, float.MaxValue, float.Epsilon, 1.234567f], static (w, v) => w.WriteSingleArray("value", v), static (r, f) => r.ReadSingleArray("value", f), false);
            RunCase<float>(factory, "Single.Single", [float.MinValue], static (w, v) => w.WriteSingleArray("value", v), static (r, f) => r.ReadSingleArray("value", f), false);
            RunCase<float>(factory, "Single.Empty", [], static (w, v) => w.WriteSingleArray("value", v), static (r, f) => r.ReadSingleArray("value", f), false);
            RunCase<float>(factory, "Single.Repeated", [float.MinValue, float.MinValue, float.MinValue], static (w, v) => w.WriteSingleArray("value", v), static (r, f) => r.ReadSingleArray("value", f), false);
            RunCase<float>(factory, "Single.Missing", [float.MinValue, float.MaxValue, float.Epsilon, 1.234567f], static (w, v) => w.WriteSingleArray("value", v), static (r, f) => r.ReadSingleArray("value", f), true);
            RunCase<double>(factory, "Double.Multiple", [double.MinValue, double.MaxValue, double.Epsilon, 1.23456789012345d], static (w, v) => w.WriteDoubleArray("value", v), static (r, f) => r.ReadDoubleArray("value", f), false);
            RunCase<double>(factory, "Double.Single", [double.MinValue], static (w, v) => w.WriteDoubleArray("value", v), static (r, f) => r.ReadDoubleArray("value", f), false);
            RunCase<double>(factory, "Double.Empty", [], static (w, v) => w.WriteDoubleArray("value", v), static (r, f) => r.ReadDoubleArray("value", f), false);
            RunCase<double>(factory, "Double.Repeated", [double.MinValue, double.MinValue, double.MinValue], static (w, v) => w.WriteDoubleArray("value", v), static (r, f) => r.ReadDoubleArray("value", f), false);
            RunCase<double>(factory, "Double.Missing", [double.MinValue, double.MaxValue, double.Epsilon, 1.23456789012345d], static (w, v) => w.WriteDoubleArray("value", v), static (r, f) => r.ReadDoubleArray("value", f), true);
            RunCase<decimal>(factory, "Decimal.Multiple", [decimal.MinValue, decimal.MaxValue, 0.1234567890123456789012345678m], static (w, v) => w.WriteDecimalArray("value", v), static (r, f) => r.ReadDecimalArray("value", f), false);
            RunCase<decimal>(factory, "Decimal.Single", [decimal.MinValue], static (w, v) => w.WriteDecimalArray("value", v), static (r, f) => r.ReadDecimalArray("value", f), false);
            RunCase<decimal>(factory, "Decimal.Empty", [], static (w, v) => w.WriteDecimalArray("value", v), static (r, f) => r.ReadDecimalArray("value", f), false);
            RunCase<decimal>(factory, "Decimal.Repeated", [decimal.MinValue, decimal.MinValue, decimal.MinValue], static (w, v) => w.WriteDecimalArray("value", v), static (r, f) => r.ReadDecimalArray("value", f), false);
            RunCase<decimal>(factory, "Decimal.Missing", [decimal.MinValue, decimal.MaxValue, 0.1234567890123456789012345678m], static (w, v) => w.WriteDecimalArray("value", v), static (r, f) => r.ReadDecimalArray("value", f), true);
            RunCase<char>(factory, "Char.Multiple", ['A', '\u00E4', '\u4E2D'], static (w, v) => w.WriteCharArray("value", v), static (r, f) => r.ReadCharArray("value", f), false);
            RunCase<char>(factory, "Char.Single", ['A'], static (w, v) => w.WriteCharArray("value", v), static (r, f) => r.ReadCharArray("value", f), false);
            RunCase<char>(factory, "Char.Empty", [], static (w, v) => w.WriteCharArray("value", v), static (r, f) => r.ReadCharArray("value", f), false);
            RunCase<char>(factory, "Char.Repeated", ['A', 'A', 'A'], static (w, v) => w.WriteCharArray("value", v), static (r, f) => r.ReadCharArray("value", f), false);
            RunCase<char>(factory, "Char.Missing", ['A', '\u00E4', '\u4E2D'], static (w, v) => w.WriteCharArray("value", v), static (r, f) => r.ReadCharArray("value", f), true);
            RunCase<string>(factory, "String.Multiple", ["", "Hello World", "\u00C4\u00D6\u00DC\u00DF", "\u041F\u0440\u0438\u0432\u0435\u0442", "\U0001F600", "  spaces  ", "a,b;c=d#e", "line1\nline2", "a\"b\\c"], static (w, v) => w.WriteStringArray("value", v), static (r, f) => r.ReadStringArray("value", f), false);
            RunCase<string>(factory, "String.Single", [""], static (w, v) => w.WriteStringArray("value", v), static (r, f) => r.ReadStringArray("value", f), false);
            RunCase<string>(factory, "String.Empty", [], static (w, v) => w.WriteStringArray("value", v), static (r, f) => r.ReadStringArray("value", f), false);
            RunCase<string>(factory, "String.Repeated", ["", "", ""], static (w, v) => w.WriteStringArray("value", v), static (r, f) => r.ReadStringArray("value", f), false);
            RunCase<string>(factory, "String.Missing", ["", "Hello World", "\u00C4\u00D6\u00DC\u00DF", "\u041F\u0440\u0438\u0432\u0435\u0442", "\U0001F600", "  spaces  ", "a,b;c=d#e", "line1\nline2", "a\"b\\c"], static (w, v) => w.WriteStringArray("value", v), static (r, f) => r.ReadStringArray("value", f), true);
            RunCase<TimeSpan>(factory, "TimeSpan.Multiple", [TimeSpan.Zero, TimeSpan.MinValue, TimeSpan.MaxValue, TimeSpan.FromTicks(1234567)], static (w, v) => w.WriteTimeSpanArray("value", v), static (r, f) => r.ReadTimeSpanArray("value", f), false);
            RunCase<TimeSpan>(factory, "TimeSpan.Single", [TimeSpan.Zero], static (w, v) => w.WriteTimeSpanArray("value", v), static (r, f) => r.ReadTimeSpanArray("value", f), false);
            RunCase<TimeSpan>(factory, "TimeSpan.Empty", [], static (w, v) => w.WriteTimeSpanArray("value", v), static (r, f) => r.ReadTimeSpanArray("value", f), false);
            RunCase<TimeSpan>(factory, "TimeSpan.Repeated", [TimeSpan.Zero, TimeSpan.Zero, TimeSpan.Zero], static (w, v) => w.WriteTimeSpanArray("value", v), static (r, f) => r.ReadTimeSpanArray("value", f), false);
            RunCase<TimeSpan>(factory, "TimeSpan.Missing", [TimeSpan.Zero, TimeSpan.MinValue, TimeSpan.MaxValue, TimeSpan.FromTicks(1234567)], static (w, v) => w.WriteTimeSpanArray("value", v), static (r, f) => r.ReadTimeSpanArray("value", f), true);
            RunCase<DateTime>(factory, "DateTime.Multiple", [DateTime.MinValue, DateTime.MaxValue, new DateTime(2026, 12, 27, 12, 30, 45, DateTimeKind.Utc).AddTicks(1234567)], static (w, v) => w.WriteDateTimeArray("value", v), static (r, f) => r.ReadDateTimeArray("value", f), false);
            RunCase<DateTime>(factory, "DateTime.Single", [DateTime.MinValue], static (w, v) => w.WriteDateTimeArray("value", v), static (r, f) => r.ReadDateTimeArray("value", f), false);
            RunCase<DateTime>(factory, "DateTime.Empty", [], static (w, v) => w.WriteDateTimeArray("value", v), static (r, f) => r.ReadDateTimeArray("value", f), false);
            RunCase<DateTime>(factory, "DateTime.Repeated", [DateTime.MinValue, DateTime.MinValue, DateTime.MinValue], static (w, v) => w.WriteDateTimeArray("value", v), static (r, f) => r.ReadDateTimeArray("value", f), false);
            RunCase<DateTime>(factory, "DateTime.Missing", [DateTime.MinValue, DateTime.MaxValue, new DateTime(2026, 12, 27, 12, 30, 45, DateTimeKind.Utc).AddTicks(1234567)], static (w, v) => w.WriteDateTimeArray("value", v), static (r, f) => r.ReadDateTimeArray("value", f), true);
            RunCase<Guid>(factory, "Guid.Multiple", [Guid.Empty, new Guid("12345678-1234-5678-90ab-1234567890ab")], static (w, v) => w.WriteGuidArray("value", v), static (r, f) => r.ReadGuidArray("value", f), false);
            RunCase<Guid>(factory, "Guid.Single", [Guid.Empty], static (w, v) => w.WriteGuidArray("value", v), static (r, f) => r.ReadGuidArray("value", f), false);
            RunCase<Guid>(factory, "Guid.Empty", [], static (w, v) => w.WriteGuidArray("value", v), static (r, f) => r.ReadGuidArray("value", f), false);
            RunCase<Guid>(factory, "Guid.Repeated", [Guid.Empty, Guid.Empty, Guid.Empty], static (w, v) => w.WriteGuidArray("value", v), static (r, f) => r.ReadGuidArray("value", f), false);
            RunCase<Guid>(factory, "Guid.Missing", [Guid.Empty, new Guid("12345678-1234-5678-90ab-1234567890ab")], static (w, v) => w.WriteGuidArray("value", v), static (r, f) => r.ReadGuidArray("value", f), true);
        }

        /// <summary>
        /// Verifies array contents, element order and fallback behavior.
        /// </summary>
        /// <typeparam name="T">The array element type.</typeparam>
        /// <param name="factory">The document formatter factory.</param>
        /// <param name="name">The test case name.</param>
        /// <param name="expected">The expected array contents.</param>
        /// <param name="write">The callback that writes the array.</param>
        /// <param name="read">The callback that reads the array.</param>
        /// <param name="missing">Whether the array is intentionally omitted.</param>
        private static void RunCase<T>(Func<IDocumentFormatter> factory, string name, T[] expected,
            Action<FormatWriterBase, T[]> write, Func<FormatReaderBase, T[]?, T[]> read, bool missing)
        {
            try
            {
                var source = factory();
                source.Writer.WriteInt32("marker", 12345);

                if (!missing)
                    write(source.Writer, expected);

                using var stream = new MemoryStream();
                source.SaveTo(stream);
                stream.Position = 0;

                var destination = factory();
                destination.LoadFrom(stream);

                if (destination.Reader.ReadInt32("marker", -1) != 12345)
                    throw new InvalidOperationException("Document marker was not preserved.");

                var actual = read(destination.Reader, missing ? expected : null);

                if (actual == null)
                    throw new InvalidOperationException("The returned array is null.");

                if (!expected.SequenceEqual(actual))
                    throw new InvalidOperationException(
                        $"Expected: [{string.Join(", ", expected)}], actual: [{string.Join(", ", actual)}]");

                Passed++;
                Console.WriteLine($"PASS | Array.{name}");
            }
            catch (Exception exception)
            {
                Failed++;
                Console.WriteLine($"FAIL | Array.{name} | {exception.GetType().Name}: {exception.Message}");
            }
        }
    }
}