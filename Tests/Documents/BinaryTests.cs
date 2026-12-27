using Sachssoft.Documents.Formats.Binary;

namespace Sachssoft.Sasodoc.Tests
{
    /// <summary>
    /// Verifies binary identifier modes and encoding options.
    /// </summary>
    internal static class BinaryTests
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
        /// Executes all binary-specific regression tests.
        /// </summary>
        public static void Run()
        {
            foreach (var mode in Enum.GetValues<BinaryIdentifierMode>())
            {
                RunCase(mode, "Scalars", TestScalars);
                RunCase(mode, "Arrays", TestArrays);
                RunCase(mode, "ReplaceScalar", TestReplaceScalar);
                RunCase(mode, "ReplaceArray", TestReplaceArray);
                RunCase(mode, "ReplaceType", TestReplaceType);
                RunCase(mode, "Reload", TestReload);
                RunCase(mode, "NestedObject", TestNestedObject);
                RunCase(mode, "ObjectArray", TestObjectArray);
                RunCase(mode, "ReadOrder", TestReadOrder);
                RunCase(mode, "Contains", TestContains);
                RunLegacyEnumTests(mode);

                foreach (var encoding in Enum.GetValues<BinaryLengthEncoding>())
                {
                    RunCase(mode, $"Encoding.{encoding}", options =>
                    {
                        options.IdentifierLengthEncoding = encoding;
                        options.LengthEncoding = encoding;
                        TestArrays(options);
                    });
                }

                ReadOnlyMemory<byte>[] magics =
                [
                    Magics.SDB, Magics.BIN, Magics.DAT,
                    Magics.SASODOCBIN, Magics.SASODOCDAT
                ];

                for (int i = 0; i < magics.Length; i++)
                {
                    var magic = magics[i];

                    RunCase(mode, $"Magic.{i}", options =>
                    {
                        options.Magic = magic;
                        TestScalars(options);
                    });
                }
            }
        }

        /// <summary>
        /// Executes an isolated binary regression test.
        /// </summary>
        /// <param name="mode">The identifier storage mode.</param>
        /// <param name="name">The test case name.</param>
        /// <param name="test">The test callback.</param>
        private static void RunCase(BinaryIdentifierMode mode, string name, Action<BinaryOptions> test)
        {
            try
            {
                test(new BinaryOptions { IdentifierMode = mode });
                Passed++;
                Console.WriteLine($"PASS | Binary.{mode}.{name}");
            }
            catch (Exception exception)
            {
                Failed++;
                Console.WriteLine($"FAIL | Binary.{mode}.{name} | {exception}");
            }
        }

        /// <summary>
        /// Saves and reloads a binary document.
        /// </summary>
        /// <param name="source">The source formatter.</param>
        /// <returns>The loaded formatter.</returns>
        private static BinaryDocumentFormatter Roundtrip(BinaryDocumentFormatter source)
        {
            using var stream = new MemoryStream();
            source.SaveTo(stream);
            stream.Position = 0;

            var destination = new BinaryDocumentFormatter(source.BinaryOptions);
            destination.LoadFrom(stream);
            return destination;
        }

        /// <summary>
        /// Verifies primitive scalar values.
        /// </summary>
        /// <param name="options">The binary options.</param>
        private static void TestScalars(BinaryOptions options)
        {
            var source = new BinaryDocumentFormatter(options);
            source.Writer.WriteInt32("number", 123);
            source.Writer.WriteString("text", "Sasodoc");
            source.Writer.WriteBoolean("active", true);

            var reader = Roundtrip(source).Reader;

            Require(reader.ReadInt32("number", -1) == 123, "Integer mismatch.");
            Require(reader.ReadString("text") == "Sasodoc", "String mismatch.");
            Require(reader.ReadBoolean("active"), "Boolean mismatch.");
        }

        /// <summary>
        /// Verifies primitive arrays and encoded lengths.
        /// </summary>
        /// <param name="options">The binary options.</param>
        private static void TestArrays(BinaryOptions options)
        {
            var source = new BinaryDocumentFormatter(options);
            int[] numbers = [10, 20, 30, 40, 50];

            source.Writer.WriteInt32Array("numbers", numbers);
            source.Writer.WriteStringArray("texts", ["Alpha", "Beta", "Gamma"]);
            source.Writer.WriteInt32Array("empty", []);

            var reader = Roundtrip(source).Reader;

            Require(reader.ReadInt32Array("numbers").SequenceEqual(numbers), "Integer array mismatch.");
            Require(reader.ReadStringArray("texts").SequenceEqual(["Alpha", "Beta", "Gamma"]), "String array mismatch.");
            Require(reader.ReadInt32Array("empty", [-1]).Length == 0, "Empty array mismatch.");
        }

        /// <summary>
        /// Verifies repeated scalar identifiers.
        /// </summary>
        /// <param name="options">The binary options.</param>
        private static void TestReplaceScalar(BinaryOptions options)
        {
            var source = new BinaryDocumentFormatter(options);
            source.Writer.WriteInt32("value", 10);
            source.Writer.WriteInt32("value", 20);

            var reader = Roundtrip(source).Reader;

            if (options.IdentifierMode == BinaryIdentifierMode.None)
            {
                Require(reader.ReadInt32("value", -1) == 10, "First sequential value mismatch.");
                Require(reader.ReadInt32("value", -1) == 20, "Second sequential value mismatch.");
                Require(!reader.Contains("value"), "Unexpected sequential entry.");
            }
            else
            {
                Require(reader.ReadInt32("value", -1) == 20, "Replacement value mismatch.");
            }
        }

        /// <summary>
        /// Verifies repeated array identifiers.
        /// </summary>
        /// <param name="options">The binary options.</param>
        private static void TestReplaceArray(BinaryOptions options)
        {
            var source = new BinaryDocumentFormatter(options);
            source.Writer.WriteInt32Array("values", [1, 2, 3]);
            source.Writer.WriteInt32Array("values", [4]);

            var reader = Roundtrip(source).Reader;

            if (options.IdentifierMode == BinaryIdentifierMode.None)
            {
                Require(reader.ReadInt32Array("values").SequenceEqual([1, 2, 3]), "First sequential array mismatch.");
            }

            Require(reader.ReadInt32Array("values").SequenceEqual([4]), "Replacement array mismatch.");
        }

        /// <summary>
        /// Verifies replacing a value with a different data type.
        /// </summary>
        /// <param name="options">The binary options.</param>
        private static void TestReplaceType(BinaryOptions options)
        {
            var source = new BinaryDocumentFormatter(options);
            source.Writer.WriteInt32("value", 123);
            source.Writer.WriteString("value", "replacement");

            var reader = Roundtrip(source).Reader;

            if (options.IdentifierMode == BinaryIdentifierMode.None)
            {
                Require(reader.ReadInt32("value", -1) == 123, "Sequential integer mismatch.");
            }
            else
            {
                Require(reader.ReadInt32("value", -1) == -1, "Obsolete integer remains.");
            }

            Require(reader.ReadString("value") == "replacement", "Replacement string mismatch.");
        }

        /// <summary>
        /// Verifies that loading a document resets its reader state.
        /// </summary>
        /// <param name="options">The binary options.</param>
        private static void TestReload(BinaryOptions options)
        {
            var source = new BinaryDocumentFormatter(options);
            source.Writer.WriteInt32("first", 10);
            source.Writer.WriteInt32("second", 20);

            using var stream = new MemoryStream();
            source.SaveTo(stream);

            var destination = new BinaryDocumentFormatter(options);

            for (int i = 0; i < 3; i++)
            {
                stream.Position = 0;
                destination.LoadFrom(stream);

                Require(destination.Reader.ReadInt32("first", -1) == 10, $"First value mismatch after load {i + 1}.");
                Require(destination.Reader.ReadInt32("second", -1) == 20, $"Second value mismatch after load {i + 1}.");
            }
        }

        /// <summary>
        /// Verifies nested objects in each identifier mode.
        /// </summary>
        /// <param name="options">The binary options.</param>
        private static void TestNestedObject(BinaryOptions options)
        {
            var source = new BinaryDocumentFormatter(options);
            var child = source.Writer.CreateWriter();
            child.WriteInt32("value", 42);
            source.Writer.Write("child", child);

            var reader = Roundtrip(source).Reader.Read("child");

            Require(reader.ReadInt32("value", -1) == 42, "Nested value mismatch.");
        }

        /// <summary>
        /// Verifies independent objects within an array.
        /// </summary>
        /// <param name="options">The binary options.</param>
        private static void TestObjectArray(BinaryOptions options)
        {
            var source = new BinaryDocumentFormatter(options);

            var first = source.Writer.CreateWriter();
            first.WriteInt32("value", 10);

            var second = source.Writer.CreateWriter();
            second.WriteInt32("value", 20);

            source.Writer.WriteArray("items", [first, second]);

            var objects = Roundtrip(source).Reader.ReadArray("items");

            Require(objects.Length == 2, "Object array length mismatch.");
            Require(objects[0].ReadInt32("value", -1) == 10, "First object mismatch.");
            Require(objects[1].ReadInt32("value", -1) == 20, "Second object mismatch.");
        }

        /// <summary>
        /// Verifies sequential and identifier-based reading order.
        /// </summary>
        /// <param name="options">The binary options.</param>
        private static void TestReadOrder(BinaryOptions options)
        {
            var source = new BinaryDocumentFormatter(options);
            source.Writer.WriteInt32("first", 10);
            source.Writer.WriteInt32("second", 20);

            var reader = Roundtrip(source).Reader;

            if (options.IdentifierMode == BinaryIdentifierMode.None)
            {
                Require(reader.ReadInt32("ignored", -1) == 10, "First sequential value mismatch.");
                Require(reader.ReadInt32("ignored", -1) == 20, "Second sequential value mismatch.");
            }
            else
            {
                Require(reader.ReadInt32("second", -1) == 20, "Second identifier mismatch.");
                Require(reader.ReadInt32("first", -1) == 10, "First identifier mismatch.");
            }
        }

        /// <summary>
        /// Verifies that checking for entries does not consume them.
        /// </summary>
        /// <param name="options">The binary options.</param>
        private static void TestContains(BinaryOptions options)
        {
            var source = new BinaryDocumentFormatter(options);
            source.Writer.WriteInt32("value", 42);

            var reader = Roundtrip(source).Reader;

            Require(reader.Contains("value"), "Existing value not found.");
            Require(reader.Contains("value"), "Contains consumed the value.");
            Require(reader.ReadInt32("value", -1) == 42, "Value mismatch.");

            if (options.IdentifierMode == BinaryIdentifierMode.None)
            {
                Require(!reader.Contains("value"), "Sequential reader did not reach the end.");
            }
            else
            {
                Require(reader.Contains("value"), "Identified value was consumed.");
                Require(!reader.Contains("missing"), "Missing identifier reported as present.");
            }
        }

        /// <summary>
        /// Verifies a required test condition.
        /// </summary>
        /// <param name="condition">The condition that must be satisfied.</param>
        /// <param name="message">The failure description.</param>
        private static void Require(bool condition, string message)
        {
            if (!condition)
            {
                throw new InvalidOperationException(message);
            }
        }

        /// <summary>
        /// Verifies controlled handling of legacy enumeration representations produced by Sasodoc 2.0.1.
        /// </summary>
        /// <param name="mode">The binary identifier mode.</param>
        private static void RunLegacyEnumTests(BinaryIdentifierMode mode)
        {
            RunCase(mode, "Legacy.Enum.Defined", options =>
                Require(LoadLegacyEnumDocument(options).Reader.ReadEnum("state", DayOfWeek.Sunday) == DayOfWeek.Sunday,
                    "Legacy enumeration fallback mismatch."));

            RunCase(mode, "Legacy.Enum.Undefined", options =>
            {
                var reader = LoadLegacyEnumDocument(options).Reader;
                reader.ReadEnum("state", DayOfWeek.Sunday);

                Require(reader.ReadEnum("undefinedState", DayOfWeek.Sunday) == DayOfWeek.Sunday,
                    "Undefined enumeration fallback mismatch.");
            });

            RunCase(mode, "Legacy.Enum.Flags", options =>
            {
                var reader = LoadLegacyEnumDocument(options).Reader;
                reader.ReadEnum("state", DayOfWeek.Sunday);
                reader.ReadEnum("undefinedState", DayOfWeek.Sunday);

                Require(reader.ReadEnum("flags", FileAccess.Read) == FileAccess.Read,
                    "Legacy flags fallback mismatch.");
            });

            RunCase(mode, "Legacy.Enum.UnknownFlags", options =>
            {
                var reader = LoadLegacyEnumDocument(options).Reader;
                reader.ReadEnum("state", DayOfWeek.Sunday);
                reader.ReadEnum("undefinedState", DayOfWeek.Sunday);
                reader.ReadEnum("flags", FileAccess.Read);

                Require(reader.ReadEnum("unknownFlags", FileAccess.Read) == FileAccess.Read,
                    "Unknown flags fallback mismatch.");
            });

            RunCase(mode, "Legacy.Enum.Array", options =>
            {
                var reader = LoadLegacyEnumDocument(options).Reader;
                reader.ReadEnum("state", DayOfWeek.Sunday);
                reader.ReadEnum("undefinedState", DayOfWeek.Sunday);
                reader.ReadEnum("flags", FileAccess.Read);
                reader.ReadEnum("unknownFlags", FileAccess.Read);

                Require(reader.ReadEnumArray<DayOfWeek>("states").SequenceEqual(
                    Array.Empty<DayOfWeek>()),
                    "Legacy enumeration array mismatch.");
            });

            RunCase(mode, "Legacy.Enum.FlagsArray", options =>
            {
                var reader = LoadLegacyEnumDocument(options).Reader;
                reader.ReadEnum("state", DayOfWeek.Sunday);
                reader.ReadEnum("undefinedState", DayOfWeek.Sunday);
                reader.ReadEnum("flags", FileAccess.Read);
                reader.ReadEnum("unknownFlags", FileAccess.Read);
                reader.ReadEnumArray<DayOfWeek>("states");

                Require(reader.ReadEnumArray<FileAccess>("permissions").SequenceEqual(
                    Array.Empty<FileAccess>()),
                    "Legacy flags array mismatch.");
            });
        }

        /// <summary>
        /// Loads an original binary document produced by Sasodoc 2.0.1.
        /// </summary>
        /// <param name="options">The binary formatting options.</param>
        /// <returns>The loaded document formatter.</returns>
        private static BinaryDocumentFormatter LoadLegacyEnumDocument(BinaryOptions options)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Binary", "2.0.1",
                $"{options.IdentifierMode}.bin");

            var formatter = new BinaryDocumentFormatter(options);

            using var stream = File.OpenRead(path);
            formatter.LoadFrom(stream);

            return formatter;
        }
    }
}