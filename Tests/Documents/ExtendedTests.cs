using Sachssoft.Documents;
using Sachssoft.Documents.Naming.Cases;
using Sachssoft.Documents.Serialization;
using System.Text;

namespace Sachssoft.Sasodoc.Tests
{
    /// <summary>
    /// Verifies extended document contracts and error handling.
    /// </summary>
    internal static class ExtendedTests
    {
        /// <summary>Gets the number of passed tests.</summary>
        public static int Passed { get; private set; }

        /// <summary>Gets the number of failed tests.</summary>
        public static int Failed { get; private set; }

        /// <summary>Runs extended tests for a document format.</summary>
        /// <param name="name">The format name.</param>
        /// <param name="factory">The formatter factory.</param>
        public static void Run(string name, Func<IDocumentFormatter> factory)
        {
            Check("MissingInt", () => RoundTrip(factory, writer => writer.WriteInt32("marker", 1), reader => reader.ReadInt32("missing", -123) == -123));
            Check("MissingString", () => RoundTrip(factory, writer => writer.WriteInt32("marker", 1), reader => reader.ReadString("missing", "fallback") == "fallback"));
            Check("MissingArray", () => RoundTrip(factory, writer => writer.WriteInt32("marker", 1), reader => reader.ReadInt32Array("missing", new[] { -123 }).SequenceEqual(new[] { -123 })));
            Check("MissingContains", () => RoundTrip(factory, writer => writer.WriteInt32("marker", 1), reader => !reader.Contains("missing") && reader.Contains("marker")));
            Check("NullString", () => RoundTrip(factory, writer => writer.WriteString("value", null), reader => reader.ReadString("value") == null));
            Check("NullArray", () => RoundTrip(factory, writer => writer.WriteInt32Array("value", null), reader => reader.ReadInt32Array("value").Length == 0));
            Check("InvalidInteger", () => RoundTrip(factory, writer => writer.WriteString("value", "not-a-number"), reader => reader.ReadInt32("value", -123) == -123));
            Check("OverflowInteger", () => RoundTrip(factory, writer => writer.WriteString("value", "999999999999999999999"), reader => reader.ReadInt32("value", -123) == -123));
            Check("InvalidBoolean", () => RoundTrip(factory, writer => writer.WriteString("value", "invalid"), reader => reader.ReadBoolean("value", true)));
            Check("InvalidGuid", () => RoundTrip(factory, writer => writer.WriteString("value", "invalid"), reader => reader.ReadGuid("value", new Guid("11111111-1111-1111-1111-111111111111")) == new Guid("11111111-1111-1111-1111-111111111111")));
            Check("InvalidDate", () => RoundTrip(factory, writer => writer.WriteString("value", "invalid"), reader => reader.ReadDateTime("value", DateTime.UnixEpoch) == DateTime.UnixEpoch));
            Check("Identifier", () => RoundTrip(factory, writer => writer.WriteInt32(new DataIdentifier("PlayerScore"), 42), reader => reader.ReadInt32(new DataIdentifier("PlayerScore")) == 42));
            Check("SemanticIdentifier", () => RoundTrip(factory, writer => writer.WriteString(new DataIdentifier("TypeName", DataIdentifierKind.Type), "test"), reader => reader.ReadString(new DataIdentifier("TypeName", DataIdentifierKind.Type)) == "test"));
            Check("PreservedName", () => RoundTrip(factory, writer => { writer.Options = new FormatOptions { PreservedPropertyNames = new[] { "PlayerScore" } }; writer.WriteInt32("PlayerScore", 42); }, reader => { reader.Options = new FormatOptions { PreservedPropertyNames = new[] { "PlayerScore" } }; return reader.ReadInt32("PlayerScore") == 42; }));
            Check("KebabName", () => RoundTrip(factory, writer => { writer.Options = new FormatOptions { PropertyNamingConvention = new KebabCase() }; writer.WriteInt32("PlayerScore", 42); }, reader => { reader.Options = new FormatOptions { PropertyNamingConvention = new KebabCase() }; return reader.ReadInt32("PlayerScore") == 42; }));
            Check("DateTimeKind", () => RoundTrip(factory, writer => writer.WriteDateTime("value", DateTime.UnixEpoch), reader => reader.ReadDateTime("value").Kind == DateTimeKind.Utc));
            Check("Serialization", () => RoundTrip(factory, writer => ((ISerialization)new ProbeSerialization()).Serialize(new ProbeDefinition { Value = 42 }, writer), reader => { var target = new ProbeDefinition(); ((ISerialization)new ProbeSerialization()).Deserialize(target, reader); return target.Value == 42; }));
            Check("CustomConverter", () => RoundTrip(factory, writer => { ConverterRegistry.Register<ProbeDefinition>(new ProbeConverter()); writer.WriteString("value", ConverterRegistry.ConvertTo(new ProbeDefinition { Value = 42 })); }, reader => ConverterRegistry.ConvertFrom(reader.ReadString("value"), typeof(ProbeDefinition)) is ProbeDefinition { Value: 42 }));
            Check("IdentifierEquality", () => new DataIdentifier("x") != new DataIdentifier("x", DataIdentifierKind.Type));
            Check("AsyncRoundTrip", () => AsyncRoundTrip(factory).GetAwaiter().GetResult());
            Check("MalformedDocument", () => RejectMalformed(name, factory));
        }

        /// <summary>Runs a test and records its result.</summary>
        /// <param name="name">The test name.</param>
        /// <param name="test">The test callback.</param>
        private static void Check(string name, Func<bool> test)
        {
            try
            {
                if (!test())
                {
                    throw new InvalidOperationException("Unexpected result.");
                }

                Passed++;
                Console.WriteLine($"PASS Extended.{name}");
            }
            catch (Exception exception)
            {
                Failed++;
                Console.WriteLine($"FAIL Extended.{name}: {exception}");
            }
        }

        /// <summary>Verifies a saved and reloaded document.</summary>
        /// <param name="factory">The formatter factory.</param>
        /// <param name="write">The write callback.</param>
        /// <param name="read">The verification callback.</param>
        /// <returns>Whether verification succeeds.</returns>
        private static bool RoundTrip(Func<IDocumentFormatter> factory, Action<FormatWriterBase> write, Func<FormatReaderBase, bool> read)
        {
            using var stream = new MemoryStream();
            var source = factory();
            source.Writer.WriteInt32("sentinel", 987);
            write(source.Writer);
            source.SaveTo(stream);
            stream.Position = 0;
            var target = factory();
            target.LoadFrom(stream);
            return target.Reader.ReadInt32("sentinel") == 987 && read(target.Reader);
        }

        /// <summary>Verifies asynchronous stream persistence.</summary>
        /// <param name="factory">The formatter factory.</param>
        /// <returns>Whether the asynchronous round trip succeeds.</returns>
        private static async Task<bool> AsyncRoundTrip(Func<IDocumentFormatter> factory)
        {
            using var stream = new MemoryStream();
            var source = factory();
            source.Writer.WriteString("value", "Grüße 世界");
            await source.SaveToAsync(stream);
            stream.Position = 0;
            var target = factory();
            await target.LoadFromAsync(stream);
            return target.Reader.ReadString("value") == "Grüße 世界";
        }

        /// <summary>Verifies rejection of a malformed document.</summary>
        /// <param name="name">The format name.</param>
        /// <param name="factory">The formatter factory.</param>
        /// <returns>Whether malformed input is rejected.</returns>
        private static bool RejectMalformed(string name, Func<IDocumentFormatter> factory)
        {
            string input = name switch
            {
                "JSON" => "{",
                "XML" => "<document>",
                "INI" => "[broken",
                "YAML" => "value: [",
                _ => "BAD!"
            };
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(input));

            try
            {
                factory().LoadFrom(stream);
                return false;
            }
            catch (Exception exception) when (exception is IOException or InvalidDataException or FormatException or System.Text.Json.JsonException or System.Xml.XmlException or YamlDotNet.Core.YamlException)
            {
                return true;
            }
        }
    }
}