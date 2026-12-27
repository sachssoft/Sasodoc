using Sachssoft.Documents;
using Sachssoft.Documents.Formats.Binary;
using Sachssoft.Documents.Formats.Ini;
using Sachssoft.Documents.Formats.Json;
using Sachssoft.Documents.Formats.Xml;
using Sachssoft.Documents.Formats.Yaml;

namespace Sachssoft.Sasodoc.Tests
{
    /// <summary>
    /// Provides the entry point for document regression tests.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Executes the document regression tests.
        /// </summary>
        /// <returns>Zero when all tests pass, otherwise one.</returns>
        private static int Main()
        {
            RunFormat("JSON", static () => new JsonDocumentFormatter());
            RunFormat("XML", static () => new XmlFormatter());
            RunFormat("INI", static () => new IniFormatter());
            RunFormat("YAML", static () => new YamlDocumentFormatter());
            RunFormat("Binary", static () => new BinaryDocumentFormatter());

            Console.WriteLine();
            Console.WriteLine("=== Binary special cases ===");
            BinaryTests.Run();
            Console.WriteLine($"Binary special cases: Passed={BinaryTests.Passed}, Failed={BinaryTests.Failed}");

            Console.WriteLine($"Total: {ScalarTests.Passed + ScalarTests.Failed + ArrayTests.Passed + ArrayTests.Failed + ObjectTests.Passed + EnumTests.Passed + ExtendedTests.Passed + ObjectTests.Failed + EnumTests.Failed + ExtendedTests.Failed + BinaryTests.Passed + BinaryTests.Failed}");
            Console.WriteLine($"Passed: {ScalarTests.Passed + ArrayTests.Passed + ObjectTests.Passed + EnumTests.Passed + ExtendedTests.Passed + BinaryTests.Passed}");
            Console.WriteLine($"Failed: {ScalarTests.Failed + ArrayTests.Failed + ObjectTests.Failed + EnumTests.Failed + ExtendedTests.Failed + BinaryTests.Failed}");

            return ScalarTests.Failed + ArrayTests.Failed + ObjectTests.Failed + EnumTests.Failed + ExtendedTests.Failed + BinaryTests.Failed == 0 ? 0 : 1;
        }

        /// <summary>
        /// Executes the tests for an individual document format.
        /// </summary>
        /// <param name="name">The document format name.</param>
        /// <param name="factory">The document formatter factory.</param>
        private static void RunFormat(string name, Func<IDocumentFormatter> factory)
        {
            int passed = ScalarTests.Passed + ArrayTests.Passed + ObjectTests.Passed + EnumTests.Passed + ExtendedTests.Passed;
            int failed = ScalarTests.Failed + ArrayTests.Failed + ObjectTests.Failed + EnumTests.Failed + ExtendedTests.Failed;

            Console.WriteLine();
            Console.WriteLine($"=== {name} ===");

            ScalarTests.Run(factory);
            ArrayTests.Run(factory);
            ObjectTests.Run(factory);
            EnumTests.Run(factory);
            ExtendedTests.Run(name, factory);

            Console.WriteLine($"{name}: Passed={ScalarTests.Passed + ArrayTests.Passed + ObjectTests.Passed + EnumTests.Passed + ExtendedTests.Passed - passed}, Failed={ScalarTests.Failed + ArrayTests.Failed + ObjectTests.Failed + EnumTests.Failed + ExtendedTests.Failed - failed}");
        }
    }
}