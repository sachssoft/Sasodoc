using Sachssoft.Documents;

namespace Sachssoft.Sasodoc.Tests
{
    /// <summary>
    /// Verifies nested document structures and object arrays.
    /// </summary>
    internal static class ObjectTests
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
        /// Executes all structural regression tests.
        /// </summary>
        /// <param name="factory">The document formatter factory.</param>
        public static void Run(Func<IDocumentFormatter> factory)
        {
            RunCase(factory, "NestedObject", WriteNestedObject, ReadNestedObject);
            RunCase(factory, "DeepObject", WriteDeepObject, ReadDeepObject);
            RunCase(factory, "SiblingObjects", WriteSiblingObjects, ReadSiblingObjects);
            RunCase(factory, "EmptyObject", WriteEmptyObject, ReadEmptyObject);
            RunCase(factory, "ObjectArray", w => WriteObjects(w, 3), r => ReadObjects(r, 3));
            RunCase(factory, "SingleObjectArray", w => WriteObjects(w, 1), r => ReadObjects(r, 1));
            RunCase(factory, "EmptyObjectArray", w => WriteObjects(w, 0), r => ReadObjects(r, 0));
            RunCase(factory, "NestedObjectArray", WriteNestedObjectArray, ReadNestedObjectArray);
            RunCase(factory, "MixedContent", WriteMixedContent, ReadMixedContent);
            RunCase(factory, "WriterIsolation", WriteWriterIsolation, ReadWriterIsolation);
            RunCase(factory, "IndependentWriters", WriteIndependentWriters, ReadIndependentWriters);
            RunCase(factory, "ReplaceObject", WriteReplaceObject, ReadReplaceObject);
            RunCase(factory, "ReplaceObjectArray", WriteReplaceObjectArray, r => ReadObjects(r, 1));
            RunCase(factory, "ReuseWriter", WriteReuseWriter, ReadReuseWriter);
            RunCase(factory, "NestedIsolation", WriteNestedIsolation, ReadNestedIsolation);
        }

        /// <summary>
        /// Executes an isolated structural roundtrip test.
        /// </summary>
        /// <param name="factory">The document formatter factory.</param>
        /// <param name="name">The test case name.</param>
        /// <param name="write">The callback that writes the document.</param>
        /// <param name="read">The callback that verifies the document.</param>
        private static void RunCase(Func<IDocumentFormatter> factory, string name,
            Action<FormatWriterBase> write, Action<FormatReaderBase> read)
        {
            try
            {
                var source = factory();
                source.Writer.WriteInt32("marker", 12345);
                write(source.Writer);

                using var stream = new MemoryStream();
                source.SaveTo(stream);
                stream.Position = 0;

                var destination = factory();
                destination.LoadFrom(stream);

                Require(destination.Reader.ReadInt32("marker", -1) == 12345, "Document marker mismatch.");
                read(destination.Reader);

                Passed++;
                Console.WriteLine($"PASS | Object.{name}");
            }
            catch (Exception exception)
            {
                Failed++;
                Console.WriteLine($"FAIL | Object.{name} | {exception}");
            }
        }

        /// <summary>
        /// Writes a nested object.
        /// </summary>
        /// <param name="writer">The parent writer.</param>
        private static void WriteNestedObject(FormatWriterBase writer)
        {
            var child = writer.CreateWriter();
            child.WriteString("name", "Jana");
            child.WriteInt32("score", 100);
            child.WriteBoolean("active", true);
            writer.Write("player", child);
        }

        /// <summary>
        /// Verifies a nested object.
        /// </summary>
        /// <param name="reader">The parent reader.</param>
        private static void ReadNestedObject(FormatReaderBase reader)
        {
            var child = reader.Read("player");

            Require(child.ReadString("name") == "Jana", "Player name mismatch.");
            Require(child.ReadInt32("score", -1) == 100, "Player score mismatch.");
            Require(child.ReadBoolean("active"), "Player state mismatch.");
        }

        /// <summary>
        /// Writes five levels of nested objects.
        /// </summary>
        /// <param name="writer">The root writer.</param>
        private static void WriteDeepObject(FormatWriterBase writer)
        {
            var child = writer.CreateWriter();
            child.WriteInt32("value", 98765);

            for (int i = 4; i >= 1; i--)
            {
                var parent = writer.CreateWriter();
                parent.Write($"level{i + 1}", child);
                child = parent;
            }

            writer.Write("level1", child);
        }

        /// <summary>
        /// Verifies five levels of nested objects.
        /// </summary>
        /// <param name="reader">The root reader.</param>
        private static void ReadDeepObject(FormatReaderBase reader)
        {
            for (int i = 1; i <= 5; i++)
                reader = reader.Read($"level{i}");

            Require(reader.ReadInt32("value", -1) == 98765, "Deep value mismatch.");
        }

        /// <summary>
        /// Writes independent sibling objects.
        /// </summary>
        /// <param name="writer">The parent writer.</param>
        private static void WriteSiblingObjects(FormatWriterBase writer)
        {
            var first = writer.CreateWriter();
            first.WriteInt32("value", 10);

            var second = writer.CreateWriter();
            second.WriteInt32("value", 20);

            writer.Write("first", first);
            writer.Write("second", second);
        }

        /// <summary>
        /// Verifies that sibling objects remain independent.
        /// </summary>
        /// <param name="reader">The parent reader.</param>
        private static void ReadSiblingObjects(FormatReaderBase reader)
        {
            Require(reader.Read("first").ReadInt32("value", -1) == 10, "First sibling mismatch.");
            Require(reader.Read("second").ReadInt32("value", -1) == 20, "Second sibling mismatch.");
        }

        /// <summary>
        /// Writes an empty nested object.
        /// </summary>
        /// <param name="writer">The parent writer.</param>
        private static void WriteEmptyObject(FormatWriterBase writer)
        {
            writer.Write("empty", writer.CreateWriter());
        }

        /// <summary>
        /// Verifies that an empty object can be read safely.
        /// </summary>
        /// <param name="reader">The parent reader.</param>
        private static void ReadEmptyObject(FormatReaderBase reader)
        {
            var child = reader.Read("empty");

            Require(child != null, "Empty object reader is null.");
            Require(child!.ReadInt32("missing", 42) == 42, "Empty object fallback mismatch.");
        }

        /// <summary>
        /// Writes an array containing independent nested objects.
        /// </summary>
        /// <param name="writer">The parent writer.</param>
        /// <param name="count">The number of objects.</param>
        private static void WriteObjects(FormatWriterBase writer, int count)
        {
            var objects = new FormatWriterBase[count];

            for (int i = 0; i < count; i++)
            {
                var child = writer.CreateWriter();
                child.WriteInt32("id", i + 1);
                child.WriteString("name", $"Item {i + 1}");
                child.WriteBoolean("active", i % 2 == 0);
                objects[i] = child;
            }

            writer.WriteArray("items", objects);
        }

        /// <summary>
        /// Verifies the contents and order of an object array.
        /// </summary>
        /// <param name="reader">The parent reader.</param>
        /// <param name="count">The expected number of objects.</param>
        private static void ReadObjects(FormatReaderBase reader, int count)
        {
            var objects = reader.ReadArray("items");

            Require(objects.Length == count, $"Expected {count} objects, actual: {objects.Length}.");

            for (int i = 0; i < count; i++)
            {
                Require(objects[i].ReadInt32("id", -1) == i + 1, $"Object {i} ID mismatch.");
                Require(objects[i].ReadString("name") == $"Item {i + 1}", $"Object {i} name mismatch.");
                Require(objects[i].ReadBoolean("active") == (i % 2 == 0), $"Object {i} state mismatch.");
            }
        }

        /// <summary>
        /// Writes an object containing an object array.
        /// </summary>
        /// <param name="writer">The root writer.</param>
        private static void WriteNestedObjectArray(FormatWriterBase writer)
        {
            var child = writer.CreateWriter();
            WriteObjects(child, 3);
            writer.Write("inventory", child);
        }

        /// <summary>
        /// Verifies an object containing an object array.
        /// </summary>
        /// <param name="reader">The root reader.</param>
        private static void ReadNestedObjectArray(FormatReaderBase reader)
        {
            ReadObjects(reader.Read("inventory"), 3);
        }

        /// <summary>
        /// Writes a combination of scalars, arrays and objects.
        /// </summary>
        /// <param name="writer">The root writer.</param>
        private static void WriteMixedContent(FormatWriterBase writer)
        {
            writer.WriteString("title", "Test document");
            writer.WriteInt32Array("numbers", [10, 20, 30]);

            WriteNestedObject(writer);
            WriteObjects(writer, 3);
        }

        /// <summary>
        /// Verifies mixed document content.
        /// </summary>
        /// <param name="reader">The root reader.</param>
        private static void ReadMixedContent(FormatReaderBase reader)
        {
            Require(reader.ReadString("title") == "Test document", "Title mismatch.");
            Require(reader.ReadInt32Array("numbers").SequenceEqual([10, 20, 30]), "Numbers mismatch.");

            ReadNestedObject(reader);
            ReadObjects(reader, 3);
        }

        /// <summary>
        /// Writes independent root and child values.
        /// </summary>
        /// <param name="writer">The root writer.</param>
        private static void WriteWriterIsolation(FormatWriterBase writer)
        {
            writer.WriteInt32("value", 10);

            var child = writer.CreateWriter();
            child.WriteInt32("value", 20);
            child.WriteString("childOnly", "child");
            writer.Write("child", child);
        }

        /// <summary>
        /// Verifies that child values do not modify the root.
        /// </summary>
        /// <param name="reader">The root reader.</param>
        private static void ReadWriterIsolation(FormatReaderBase reader)
        {
            Require(reader.ReadInt32("value", -1) == 10, "Root value was modified.");
            Require(!reader.Contains("childOnly"), "Child property leaked into root.");
            Require(reader.Read("child").ReadInt32("value", -1) == 20, "Child value mismatch.");
        }

        /// <summary>
        /// Creates and populates two independent child writers.
        /// </summary>
        /// <param name="writer">The root writer.</param>
        private static void WriteIndependentWriters(FormatWriterBase writer)
        {
            var first = writer.CreateWriter();
            var second = writer.CreateWriter();

            first.WriteInt32("value", 100);
            second.WriteInt32("value", 200);

            writer.Write("first", first);
            writer.Write("second", second);
        }

        /// <summary>
        /// Verifies that independent writers preserve their values.
        /// </summary>
        /// <param name="reader">The root reader.</param>
        private static void ReadIndependentWriters(FormatReaderBase reader)
        {
            Require(reader.Read("first").ReadInt32("value", -1) == 100, "First writer mismatch.");
            Require(reader.Read("second").ReadInt32("value", -1) == 200, "Second writer mismatch.");
            Require(!reader.Contains("value"), "Independent writer modified root.");
        }

        /// <summary>
        /// Replaces an existing object with a smaller object.
        /// </summary>
        /// <param name="writer">The root writer.</param>
        private static void WriteReplaceObject(FormatWriterBase writer)
        {
            var first = writer.CreateWriter();
            first.WriteInt32("value", 10);
            first.WriteString("obsolete", "old");

            var nested = first.CreateWriter();
            nested.WriteInt32("value", 99);
            first.Write("nested", nested);

            writer.Write("item", first);

            var replacement = writer.CreateWriter();
            replacement.WriteInt32("value", 20);
            writer.Write("item", replacement);
        }

        /// <summary>
        /// Verifies that replacing an object removes obsolete data.
        /// </summary>
        /// <param name="reader">The root reader.</param>
        private static void ReadReplaceObject(FormatReaderBase reader)
        {
            var item = reader.Read("item");

            Require(item.ReadInt32("value", -1) == 20, "Replacement value mismatch.");
            Require(!item.Contains("obsolete"), "Obsolete property remains.");
            Require(!item.Contains("nested"), "Obsolete nested object remains.");
        }

        /// <summary>
        /// Replaces an object array with a shorter array.
        /// </summary>
        /// <param name="writer">The root writer.</param>
        private static void WriteReplaceObjectArray(FormatWriterBase writer)
        {
            WriteObjects(writer, 5);
            WriteObjects(writer, 1);
        }

        /// <summary>
        /// Writes the same child writer to two properties.
        /// </summary>
        /// <param name="writer">The root writer.</param>
        private static void WriteReuseWriter(FormatWriterBase writer)
        {
            var child = writer.CreateWriter();
            child.WriteInt32("value", 123);

            writer.Write("first", child);
            writer.Write("second", child);
        }

        /// <summary>
        /// Verifies that both inserted objects preserve their data.
        /// </summary>
        /// <param name="reader">The root reader.</param>
        private static void ReadReuseWriter(FormatReaderBase reader)
        {
            Require(reader.Read("first").ReadInt32("value", -1) == 123, "First insertion mismatch.");
            Require(reader.Read("second").ReadInt32("value", -1) == 123, "Second insertion mismatch.");
        }

        /// <summary>
        /// Writes a nested structure with distinct property names.
        /// </summary>
        /// <param name="writer">The root writer.</param>
        private static void WriteNestedIsolation(FormatWriterBase writer)
        {
            var parent = writer.CreateWriter();
            parent.WriteInt32("parentValue", 100);

            var child = parent.CreateWriter();
            child.WriteInt32("childValue", 200);

            parent.Write("child", child);
            writer.Write("parent", parent);
        }

        /// <summary>
        /// Verifies that nested properties remain in their intended scope.
        /// </summary>
        /// <param name="reader">The root reader.</param>
        private static void ReadNestedIsolation(FormatReaderBase reader)
        {
            var parent = reader.Read("parent");
            var child = parent.Read("child");

            Require(!reader.Contains("parentValue"), "Parent property leaked into root.");
            Require(!reader.Contains("childValue"), "Child property leaked into root.");
            Require(!parent.Contains("childValue"), "Child property leaked into parent.");
            Require(!child.Contains("parentValue"), "Parent property leaked into child.");
            Require(parent.ReadInt32("parentValue", -1) == 100, "Parent value mismatch.");
            Require(child.ReadInt32("childValue", -1) == 200, "Child value mismatch.");
        }

        /// <summary>
        /// Verifies a required test condition.
        /// </summary>
        /// <param name="condition">The condition that must be satisfied.</param>
        /// <param name="message">The failure description.</param>
        private static void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
    }
}