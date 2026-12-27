using Sachssoft.Documents.Naming.Cases;
using Sachssoft.Documents.Naming;
using Sachssoft.Documents;

namespace Sachssoft.Sasodoc.Tests
{
    /// <summary>
    /// Verifies enumeration serialization and fallback behavior.
    /// </summary>
    internal static class EnumTests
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
        /// Executes enumeration regression tests for a document format.
        /// </summary>
        /// <param name="factory">The document formatter factory.</param>
        public static void Run(Func<IDocumentFormatter> factory)
        {
            RunNamingTests(factory);
            RunParserTests(factory);
            RunNegativeParserTests(factory);
            RunMalformedEnumTests(factory);

            RunScalar(factory, "State.None", TestState.None);
            RunScalar(factory, "State.Active", TestState.Active);
            RunScalar(factory, "State.Inactive", TestState.Inactive);
            RunScalar(factory, "State.Negative", TestState.Negative);

            RunScalar(factory, "Flags.None", TestPermission.None);
            RunScalar(factory, "Flags.Read", TestPermission.Read);
            RunScalar(factory, "Flags.Write", TestPermission.Write);
            RunScalar(factory, "Flags.Execute", TestPermission.Execute);
            RunScalar(factory, "Flags.Combined", TestPermission.Read | TestPermission.Write);
            RunScalar(factory, "Flags.All", TestPermission.Read | TestPermission.Write | TestPermission.Execute);

            RunScalar(factory, "Unsigned.None", TestUnsigned.None);
            RunScalar(factory, "Unsigned.High", TestUnsigned.High);
            RunScalar(factory, "Unsigned.Maximum", TestUnsigned.Maximum);

            RunArray(factory, "Array.State", new[] { TestState.None, TestState.Active, TestState.Negative });
            RunArray(factory, "Array.Flags", new[] { TestPermission.Read, TestPermission.Read | TestPermission.Write, TestPermission.Execute });
            RunArray(factory, "Array.Unsigned", new[] { TestUnsigned.None, TestUnsigned.High, TestUnsigned.Maximum });
            RunArray(factory, "Array.Empty", Array.Empty<TestState>());
            RunArray(factory, "Array.Single", new[] { TestState.Active });
            RunArray(factory, "Array.Repeated", new[] { TestState.Active, TestState.Active, TestState.Active });

            RunCase(factory, "MissingScalar", static _ => { }, reader =>
            {
                Require(reader.ReadEnum("missing", TestState.Inactive) == TestState.Inactive, "Scalar fallback mismatch.");
            });

            RunCase(factory, "MissingFlags", static _ => { }, reader =>
            {
                var fallback = TestPermission.Read | TestPermission.Write;
                Require(reader.ReadEnum("missing", fallback) == fallback, "Flags fallback mismatch.");
            });

            RunCase(factory, "MissingArray", static _ => { }, reader =>
            {
                Require(reader.ReadEnumArray("missing", new[] { TestState.Active }).SequenceEqual(new[] { TestState.Active }), "Array fallback mismatch.");
            });

            RunCase(factory, "UndefinedScalar", writer => writer.WriteEnum("value", (TestState)99), reader =>
            {
                Require(reader.ReadEnum("value", TestState.Inactive) == TestState.Inactive, "Undefined value did not return fallback.");
            });

            RunCase(factory, "UndefinedNegative", writer => writer.WriteEnum("value", (TestState)(-99)), reader =>
            {
                Require(reader.ReadEnum("value", TestState.Active) == TestState.Active, "Undefined negative value did not return fallback.");
            });

            RunCase(factory, "UndefinedUnsigned", writer => writer.WriteEnum("value", (TestUnsigned)123UL), reader =>
            {
                Require(reader.ReadEnum("value", TestUnsigned.Maximum) == TestUnsigned.Maximum, "Undefined unsigned value did not return fallback.");
            });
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
        /// Verifies the roundtrip of an enumeration array.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="factory">The document formatter factory.</param>
        /// <param name="name">The test case name.</param>
        /// <param name="values">The expected enumeration values.</param>
        private static void RunArray<TEnum>(Func<IDocumentFormatter> factory, string name, TEnum[] values) where TEnum : struct, Enum
        {
            var expected = values.ToArray();

            RunCase(factory, name, writer => writer.WriteEnumArray("value", values), reader =>
            {
                var actual = reader.ReadEnumArray("value", new[] { default(TEnum) });
                Require(actual.SequenceEqual(expected), $"Expected [{string.Join(", ", expected)}], actual [{string.Join(", ", actual)}].");
            });
        }

        /// <summary>
        /// Executes an isolated enumeration regression test.
        /// </summary>
        /// <param name="factory">The document formatter factory.</param>
        /// <param name="name">The test case name.</param>
        /// <param name="write">The callback that writes test data.</param>
        /// <param name="read">The callback that verifies loaded data.</param>
        private static void RunCase(Func<IDocumentFormatter> factory, string name, Action<FormatWriterBase> write, Action<FormatReaderBase> read)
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
                Console.WriteLine($"PASS | Enum.{name}");
            }
            catch (Exception exception)
            {
                Failed++;
                Console.WriteLine($"FAIL | Enum.{name} | {exception}");
            }
        }

        /// <summary>
        /// Verifies the roundtrip of an enumeration value.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="factory">The document formatter factory.</param>
        /// <param name="name">The test case name.</param>
        /// <param name="value">The expected enumeration value.</param>
        private static void RunScalar<TEnum>(Func<IDocumentFormatter> factory, string name, TEnum value) where TEnum : struct, Enum
        {
            var fallback = Enum.GetValues<TEnum>().First(candidate => !EqualityComparer<TEnum>.Default.Equals(candidate, value));

            RunCase(factory, name, writer => writer.WriteEnum("value", value), reader =>
            {
                var actual = reader.ReadEnum("value", fallback);
                Require(EqualityComparer<TEnum>.Default.Equals(value, actual), $"Expected {value}, actual {actual}.");
            });
        }

        /// <summary>
        /// Tests enumeration conversion with built-in and custom naming conventions.
        /// </summary>
        /// <param name="factory">The document formatter factory.</param>
        private static void RunNamingTests(Func<IDocumentFormatter> factory)
        {
            var conventions = new INamingConvention[]
            {
                new CamelCase(),
                new ConstantCase(),
                new DotCase(),
                new FlatCase(),
                new KebabCase(),
                new PascalCase(),
                new PathCase(),
                new SentenceCase(),
                new SnakeCase(),
                new TitleCase(),
                new TrainCase()
            };

            foreach (var convention in conventions)
            {
                var options = new FormatOptions { FieldNamingConvention = convention };
                RunNamingCase(factory, convention.GetType().Name, options);
            }

            foreach (var separator in new[] { ", ", ",", " ", " | ", "+", "; ", "::", " / ", "  ", " && " })
            {
                var options = new FormatOptions { EnumFlagsSeparator = separator };
                RunNamingCase(factory, $"Separator[{separator}]", options);
            }

            foreach (var separator in new[] { ", ", " | ", " ", "::" })
            {
                var options = new FormatOptions
                {
                    EnumFlagsSeparator = separator,
                    TrimEnumFlags = false
                };

                RunNamingCase(factory, $"StrictSeparator[{separator}]", options);
            }

            var customOptions = new FormatOptions
            {
                FieldNamingConvention = new CustomNamingCase(null, "::", _ => CharacterCasing.Lower),
                EnumFlagsSeparator = " | "
            };

            RunNamingCase(factory, "CustomNaming", customOptions);

            var preservedOptions = new FormatOptions
            {
                FieldNamingConvention = new SnakeCase(),
                PreservedFieldNames = new[] { "Read", "Write" }
            };

            RunNamingCase(factory, "PreservedFieldNames", preservedOptions);

            var caseOptions = new FormatOptions
            {
                IgnoreEnumCase = true
            };

            RunNamingCase(factory, "IgnoreEnumCase", caseOptions);
        }

        /// <summary>
        /// Tests scalar and array enumeration values with configured naming options.
        /// </summary>
        /// <param name="factory">The document formatter factory.</param>
        /// <param name="name">The test case name.</param>
        /// <param name="options">The configured formatting options.</param>
        private static void RunNamingCase(Func<IDocumentFormatter> factory, string name, FormatOptions options)
        {
            RunCase(factory, $"Enum.Naming.{name}", writer =>
            {
                writer.Options = options;
                writer.WriteEnum("state", TestState.Active);
                writer.WriteEnum("permission", TestPermission.Read | TestPermission.Write);
                writer.WriteEnumArray("permissions", new[]
                {
                    TestPermission.None,
                    TestPermission.Read,
                    TestPermission.Read | TestPermission.Write,
                    TestPermission.Read | TestPermission.Write | TestPermission.Execute
                });
            }, reader =>
            {
                reader.Options = options;

                if (reader.ReadEnum("state", TestState.Inactive) != TestState.Active)
                {
                    throw new InvalidOperationException("Scalar enumeration mismatch.");
                }

                if (reader.ReadEnum("permission", TestPermission.None) != (TestPermission.Read | TestPermission.Write))
                {
                    throw new InvalidOperationException("Combined flags mismatch.");
                }

                var expected = new[]
                {
                    TestPermission.None,
                    TestPermission.Read,
                    TestPermission.Read | TestPermission.Write,
                    TestPermission.Read | TestPermission.Write | TestPermission.Execute
                };

                if (!reader.ReadEnumArray<TestPermission>("permissions").SequenceEqual(expected))
                {
                    throw new InvalidOperationException("Enumeration array mismatch.");
                }
            });
        }

        /// <summary>
        /// Tests enumeration escaping and parser edge cases.
        /// </summary>
        /// <param name="factory">The document formatter factory.</param>
        private static void RunParserTests(Func<IDocumentFormatter> factory)
        {
            foreach (var separator in new[] { ", ", ",", " ", " | ", "::", "+", "; ", " / ", "\"" })
            {
                var options = new FormatOptions
                {
                    FieldNamingConvention = new CustomNamingCase(null, separator, _ => CharacterCasing.Lower)
                };

                RunAccessCase(factory, $"EmbeddedSeparator[{separator}]", options, options);
            }

            foreach (var separator in new[] { ", ", " ", "::", " | ", "+" })
            {
                var options = new FormatOptions
                {
                    FieldNamingConvention = new CustomNamingCase(null, separator, _ => CharacterCasing.Lower),
                    EnumFlagsSeparator = separator
                };

                RunAccessCase(factory, $"MatchingSeparator[{separator}]", options, options);
            }

            var writerOptions = new FormatOptions
            {
                FieldNamingConvention = new ConstantCase()
            };

            var readerOptions = new FormatOptions
            {
                FieldNamingConvention = new SnakeCase(),
                IgnoreEnumCase = true
            };

            RunAccessCase(factory, "DifferentCase", writerOptions, readerOptions);

            var strictOptions = new FormatOptions
            {
                FieldNamingConvention = new CustomNamingCase(null, "::", _ => CharacterCasing.Lower),
                EnumFlagsSeparator = "::",
                TrimEnumFlags = false
            };

            RunAccessCase(factory, "StrictEscaping", strictOptions, strictOptions);

            var aliasOptions = new FormatOptions
            {
                FieldNamingConvention = new SnakeCase()
            };

            RunCase(factory, "Enum.Parser.Alias", writer =>
            {
                writer.Options = aliasOptions;
                writer.WriteEnum("access", TestAccess.ReadPermission);
            }, reader =>
            {
                reader.Options = aliasOptions;

                if (reader.ReadEnum("access", TestAccess.None) != TestAccess.ReadAccess)
                {
                    throw new InvalidOperationException("Enumeration alias mismatch.");
                }
            });
        }

        /// <summary>
        /// Tests enumeration values with independently configured writer and reader options.
        /// </summary>
        /// <param name="factory">The document formatter factory.</param>
        /// <param name="name">The test case name.</param>
        /// <param name="writerOptions">The writer formatting options.</param>
        /// <param name="readerOptions">The reader formatting options.</param>
        private static void RunAccessCase(Func<IDocumentFormatter> factory, string name, FormatOptions writerOptions, FormatOptions readerOptions)
        {
            var combined = TestAccess.ReadAccess | TestAccess.WriteAccess;
            var all = combined | TestAccess.ExecuteAccess;
            var expected = new[] { TestAccess.None, TestAccess.ReadAccess, TestAccess.WriteAccess, combined, all };

            RunCase(factory, $"Enum.Parser.{name}", writer =>
            {
                writer.Options = writerOptions;
                writer.WriteEnum("single", TestAccess.WriteAccess);
                writer.WriteEnum("combined", combined);
                writer.WriteEnum("all", all);
                writer.WriteEnumArray("access", expected);
            }, reader =>
            {
                reader.Options = readerOptions;

                if (reader.ReadEnum("single", TestAccess.None) != TestAccess.WriteAccess)
                {
                    throw new InvalidOperationException("Single flag mismatch.");
                }

                if (reader.ReadEnum("combined", TestAccess.None) != combined)
                {
                    throw new InvalidOperationException("Combined flags mismatch.");
                }

                if (reader.ReadEnum("all", TestAccess.None) != all)
                {
                    throw new InvalidOperationException("All flags mismatch.");
                }

                if (!reader.ReadEnumArray<TestAccess>("access").SequenceEqual(expected))
                {
                    throw new InvalidOperationException("Flag array mismatch.");
                }
            });
        }

        /// <summary>
        /// Tests invalid enumeration parser configurations and ambiguous names.
        /// </summary>
        /// <param name="factory">The document formatter factory.</param>
        private static void RunNegativeParserTests(Func<IDocumentFormatter> factory)
        {
            var collisionOptions = new FormatOptions
            {
                FieldNamingConvention = new CollisionNamingCase()
            };

            RunRejectedWriteCase<InvalidOperationException>(factory, "FlagsCollision", collisionOptions,
                writer => writer.WriteEnum("value", TestAccess.ReadAccess));

            RunRejectedWriteCase<InvalidOperationException>(factory, "CombinedFlagsCollision", collisionOptions,
                writer => writer.WriteEnum("value", TestAccess.ReadAccess | TestAccess.WriteAccess));

            RunRejectedWriteCase<InvalidOperationException>(factory, "FlagsArrayCollision", collisionOptions,
                writer => writer.WriteEnumArray("value", new[] { TestAccess.ReadAccess, TestAccess.WriteAccess }));

            RunRejectedWriteCase<InvalidOperationException>(factory, "ScalarCollision", collisionOptions,
                writer => writer.WriteEnum("value", TestState.Active));

            RunRejectedWriteCase<InvalidOperationException>(factory, "ScalarArrayCollision", collisionOptions,
                writer => writer.WriteEnumArray("value", new[] { TestState.Active, TestState.Inactive }));

            foreach (var separator in new[] { string.Empty, "\"", "a\"b" })
            {
                var options = new FormatOptions { EnumFlagsSeparator = separator };

                RunRejectedWriteCase<ArgumentException>(factory, $"InvalidSeparator[{separator}]", options,
                    writer => writer.WriteEnum("value", TestAccess.ReadAccess | TestAccess.WriteAccess));
            }

            var strictReaderOptions = new FormatOptions
            {
                FieldNamingConvention = new SnakeCase(),
                IgnoreEnumCase = false
            };

            RunCase(factory, "Enum.Parser.StrictCase", writer =>
            {
                writer.Options = new FormatOptions { FieldNamingConvention = new ConstantCase() };
                writer.WriteEnum("value", TestAccess.WriteAccess);
            }, reader =>
            {
                reader.Options = strictReaderOptions;

                if (reader.ReadEnum("value", TestAccess.None) != TestAccess.None)
                {
                    throw new InvalidOperationException("Case-sensitive parsing accepted a different name.");
                }
            });

            RunCase(factory, "Enum.Parser.UnknownFlag", writer =>
            {
                writer.WriteEnum("value", (TestAccess)128);
            }, reader =>
            {
                if (reader.ReadEnum("value", TestAccess.ExecuteAccess) != TestAccess.ExecuteAccess)
                {
                    throw new InvalidOperationException("Unknown flag did not return the configured fallback.");
                }
            });
        }

        /// <summary>
        /// Tests whether an invalid enumeration write is rejected.
        /// </summary>
        /// <typeparam name="TException">The expected exception type.</typeparam>
        /// <param name="factory">The document formatter factory.</param>
        /// <param name="name">The test case name.</param>
        /// <param name="options">The formatting options.</param>
        /// <param name="write">The invalid write operation.</param>
        private static void RunRejectedWriteCase<TException>(Func<IDocumentFormatter> factory, string name, FormatOptions options, Action<FormatWriterBase> write) where TException : Exception
        {
            try
            {
                var formatter = factory();
                formatter.Writer.Options = options;
                write(formatter.Writer);

                Failed++;
                Console.WriteLine($"FAIL Enum.Parser.{name}: Expected {typeof(TException).Name}.");
            }
            catch (TException)
            {
                Passed++;
                Console.WriteLine($"PASS Enum.Parser.{name}");
            }
            catch (Exception exception)
            {
                Failed++;
                Console.WriteLine($"FAIL Enum.Parser.{name}: {exception}");
            }
        }
        /// <summary>
        /// Verifies fallback behavior for malformed enumeration representations.
        /// </summary>
        /// <param name="factory">The document formatter factory.</param>
        private static void RunMalformedEnumTests(Func<IDocumentFormatter> factory)
        {
            var cases = new (string Name, string Value)[]
            {
                ("UnknownName", "unknown_access"),
                ("UnknownFlag", "read_access, unknown_access"),
                ("TrailingSeparator", "read_access,"),
                ("LeadingSeparator", ",read_access"),
                ("RepeatedSeparator", "read_access,,write_access"),
                ("UnclosedQuote", "\"read_access"),
                ("UnexpectedQuote", "read\"_access"),
                ("TrailingQuotedContent", "\"read_access\"junk"),
                ("UnclosedSecondFlag", "read_access, \"write_access"),
                ("InvalidNumericValue", "999999999999999999999")
            };

            foreach (var item in cases)
            {
                RunCase(factory, "Malformed." + item.Name, writer =>
                {
                    writer.Options = new FormatOptions
                    {
                        FieldNamingConvention = new RawEnumNamingCase(item.Value)
                    };

                    writer.WriteEnum("value", TestState.Active);
                }, reader =>
                {
                    if (reader.ReadEnum("value", TestAccess.ExecuteAccess) != TestAccess.ExecuteAccess)
                    {
                        throw new InvalidOperationException("Malformed enumeration fallback mismatch.");
                    }
                });
            }
        }

    }
}