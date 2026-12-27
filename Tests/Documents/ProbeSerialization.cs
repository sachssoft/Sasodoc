using Sachssoft.Documents;
using Sachssoft.Documents.Serialization;

namespace Sachssoft.Sasodoc.Tests
{
    /// <summary>Serializes a test value.</summary>
    internal sealed class ProbeSerialization : SerializationBase<ProbeDefinition>
    {
        /// <inheritdoc/>
        public override void Serialize(ProbeDefinition source, FormatWriterBase writer) => writer.WriteInt32("value", source.Value);

        /// <inheritdoc/>
        public override void Deserialize(ProbeDefinition target, FormatReaderBase reader) => target.Value = reader.ReadInt32("value");
    }
}