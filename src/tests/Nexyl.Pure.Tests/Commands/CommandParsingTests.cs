using System;
using Nexyl.Core.Editor.Commands;
using NUnit.Framework;

namespace Nexyl.Pure.Tests.Commands
{
    internal sealed class CommandIdsTests
    {
        [TestCase("nexyl.setup.apply")]
        [TestCase("nexyl.core.list_commands")]
        [TestCase("game.tools.bake2")]
        public void IsValid_WellFormed_ReturnsTrue(string id) => Assert.That(CommandIds.IsValid(id), Is.True);

        [TestCase(null)]
        [TestCase("")]
        [TestCase("nexyl.setup")]
        [TestCase("nexyl.setup.apply.now")]
        [TestCase("Nexyl.setup.apply")]
        [TestCase("nexyl..apply")]
        [TestCase("nexyl.setup.")]
        [TestCase("nexyl.2setup.apply")]
        [TestCase("nexyl.set-up.apply")]
        public void IsValid_Malformed_ReturnsFalse(string? id) => Assert.That(CommandIds.IsValid(id), Is.False);
    }

    internal sealed class CommandArgumentsTests
    {
        [Test]
        public void TryParse_NameValueItems_KeepsValuesWithEquals()
        {
            Assert.That(CommandArguments.TryParse(new[] { "path=a=b", "empty=" }, out var args, out var invalid), Is.True);

            Assert.That(invalid, Is.Null);
            Assert.That(args.TryGet("path", out var path), Is.True);
            Assert.That(path, Is.EqualTo("a=b"));
            Assert.That(args.TryGet("empty", out var empty) && empty == string.Empty, Is.True);
            Assert.That(args.Names, Is.EqualTo(new[] { "empty", "path" }));
        }

        [TestCase("noequals")]
        [TestCase("=value")]
        public void TryParse_ItemWithoutName_Fails(string item)
        {
            Assert.That(CommandArguments.TryParse(new[] { item }, out _, out var invalid), Is.False);
            Assert.That(invalid, Is.EqualTo(item));
        }

        [Test]
        public void TryParseInline_SemicolonSeparatedPairs_IgnoresEmptyEntries()
        {
            Assert.That(CommandArguments.TryParseInline(" profile=Assets/P.asset ;; confirm=true;", out var args, out _), Is.True);

            Assert.That(args.Names, Is.EqualTo(new[] { "confirm", "profile" }));
            Assert.That(args.IsConfirmed, Is.True);
        }

        [TestCase(null)]
        [TestCase("")]
        public void TryParseInline_NoText_GivesEmpty(string? text)
        {
            Assert.That(CommandArguments.TryParseInline(text, out var args, out _), Is.True);
            Assert.That(args.Names, Is.Empty);
        }

        [Test]
        public void TryParseInline_ItemWithoutName_Fails()
        {
            Assert.That(CommandArguments.TryParseInline("a=1;novalue", out _, out var invalid), Is.False);
            Assert.That(invalid, Is.EqualTo("novalue"));
        }

        [Test]
        public void IsConfirmed_ConfirmTrueAnyCase_ReturnsTrue()
        {
            Assert.That(CommandRunnerTests.Args("confirm=TRUE").IsConfirmed, Is.True);
            Assert.That(CommandRunnerTests.Args("confirm=yes").IsConfirmed, Is.False);
            Assert.That(CommandArguments.Empty.IsConfirmed, Is.False);
        }

        [Test]
        public void With_ExistingName_ReplacesValue()
        {
            var args = CommandRunnerTests.Args("confirm=false").With("confirm", "true");

            Assert.That(args.IsConfirmed, Is.True);
            Assert.That(args.Names.Count, Is.EqualTo(1));
        }
    }

    internal sealed class CommandLineRequestTests
    {
        [Test]
        public void TryParse_UnityCommandLine_ReadsNexylOptionsOnly()
        {
            var args = new[]
            {
                "Unity.exe", "-batchmode", "-executeMethod", "X.Run", "-nexylCommand", "nexyl.setup.plan",
                "-nexylArg", "profile=Assets/P.asset", "-nexylArg", "confirm=true", "-nexylResult", "Logs/r.json",
            };

            Assert.That(CommandLineRequest.TryParse(args, out var request, out var error), Is.True, error);

            Assert.That(request!.CommandId, Is.EqualTo("nexyl.setup.plan"));
            Assert.That(request.Arguments.IsConfirmed, Is.True);
            Assert.That(request.ResultPath, Is.EqualTo("Logs/r.json"));
        }

        [Test]
        public void TryParse_NoResultOption_UsesDefaultPath()
        {
            Assert.That(CommandLineRequest.TryParse(new[] { "-nexylCommand", "nexyl.core.list_commands" }, out var request, out _), Is.True);
            Assert.That(request!.ResultPath, Is.EqualTo(CommandLineRequest.DefaultResultPath));
        }

        [TestCase(new[] { "-batchmode" }, "No command")]
        [TestCase(new[] { "-nexylCommand" }, "needs a value")]
        [TestCase(new[] { "-nexylCommand", "nexyl.a.b", "-nexylArg", "bad" }, "name=value")]
        public void TryParse_InvalidCommandLine_ReturnsError(string[] args, string expected)
        {
            Assert.That(CommandLineRequest.TryParse(args, out var request, out var error), Is.False);
            Assert.That(request, Is.Null);
            Assert.That(error, Does.Contain(expected));
        }
    }

    internal sealed class JsonWriterTests
    {
        [Test]
        public void Write_NestedValues_ProducesCompactJson()
        {
            var writer = new JsonWriter();
            writer.WriteStartObject();
            writer.WriteString("a", "x");
            writer.WritePropertyName("list");
            writer.WriteStartArray();
            writer.WriteNumber(1);
            writer.WriteBool(false);
            writer.WriteNull();
            writer.WriteStartObject();
            writer.WriteEndObject();
            writer.WriteEndArray();
            writer.WriteNumber("n", -5);
            writer.WriteEndObject();

            Assert.That(writer.ToString(), Is.EqualTo("{\"a\":\"x\",\"list\":[1,false,null,{}],\"n\":-5}"));
        }

        [Test]
        public void WriteString_ControlAndQuoteCharacters_AreEscaped()
        {
            var writer = new JsonWriter();
            writer.WriteString("q\"b\\n\n\t\u0001" + (char)0x2028);

            Assert.That(writer.ToString(), Is.EqualTo("\"q\\\"b\\\\n\\n\\t\\u0001\\u2028\""));
        }

        [Test]
        public void Write_InvalidSequence_Throws()
        {
            var writer = new JsonWriter();
            Assert.Throws<InvalidOperationException>(() => writer.WritePropertyName("a"));
            writer.WriteStartObject();
            writer.WritePropertyName("a");
            Assert.Throws<InvalidOperationException>(() => writer.WriteEndObject());
            writer.WriteNull();
            writer.WriteEndObject();
            Assert.Throws<InvalidOperationException>(() => writer.WriteNull());
        }
    }
}
