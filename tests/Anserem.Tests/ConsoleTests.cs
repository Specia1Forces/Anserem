using Anserem.Readers;

namespace Anserem.Tests;

public class ConsoleTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory().FullName;
    public void Dispose() => Directory.Delete(_directory, recursive: true);

    private string Run(string commands)
    {
        using var output = new StringWriter();
        new ConsoleUI(new StringReader(commands), output, _directory).Run();
        return output.ToString();
    }

    [Fact]
    public void ReaderConsumesTwoLinesPerLetter()
    {
        var reader = new ConsoleEmailReader(new StringReader("a@b.ru\n\nc@d.ru\ne@f.ru\n"), TextWriter.Null);
        Assert.Equal("", Assert.Single(reader.Read()).Copy);
        Assert.Equal("e@f.ru", Assert.Single(reader.Read()).Copy);
        Assert.Throws<EndOfStreamException>(() => reader.Read());
    }

    [Fact]
    public void RetriesOnlyTheInvalidField()
    {
        var log = Run("x\n1\n2\nclient@vtb.ru\nbad\n\n0\n");
        Assert.Contains("Введите 1, 2, 3, 4 или 0", log);
        Assert.Contains("Некорректный адрес: 2", log);
        Assert.True(log.IndexOf("Некорректный адрес: 2") < log.IndexOf("Введите Copy"));
        Assert.Contains("Некорректный адрес: bad", log);
        Assert.Contains("До обработки:", log);
        Assert.Contains("После обработки:", log);
        Assert.Contains("Copy: a.aleksandrov@vtb.ru", log);
    }

    [Theory]
    [InlineData("1\n0\n")]
    [InlineData("1\nclient@vtb.ru\n0\n")]
    [InlineData("1\nbad\n 0 \n")]
    public void CancelsWithoutProcessingAndReturnsToMenu(string commands)
    {
        var log = Run(commands + "1\nclient@alfa.com\n\n0\n");
        Assert.DoesNotContain("В файле нет писем", log);
        Assert.DoesNotContain("a.aleksandrov@vtb.ru", log);
        Assert.Single(log.Split('\n'), line => line.Contains("Письмо №"));
        Assert.Contains("Copy: v.vladislavovich@alfa.com", log);
    }

    [Fact]
    public void ManualInputWithFileRulesShowsBothVersions()
    {
        File.WriteAllText(Path.Combine(_directory, "rules.json"), """
            [{"domain":"vtb.ru","exceptions":[],"additionalAddresses":["custom@vtb.ru"]}]
            """);
        var log = Run("2\nclient@vtb.ru\nfriend@mail.ru\n0\n").ReplaceLineEndings("\n");
        Assert.Contains("До обработки:\nTo: client@vtb.ru\nCopy: friend@mail.ru\n", log);
        Assert.Contains("После обработки:\nTo: client@vtb.ru\nCopy: friend@mail.ru; custom@vtb.ru;", log);
    }

    [Fact]
    public void SwitchesRulesAndContinuesAfterBadAddress()
    {
        File.WriteAllText(Path.Combine(_directory, "rules.json"), """
            [{"domain":"vtb.ru","exceptions":[],"additionalAddresses":["custom@vtb.ru"]}]
            """);
        File.WriteAllText(Path.Combine(_directory, "emails.json"), """
            [{"to":"bad"},{"to":"client@vtb.ru"}]
            """);
        var log = Run("4\n3\n0\n");
        Assert.Contains("Ошибка обработки письма", log);
        Assert.Contains("Copy: custom@vtb.ru", log);
        Assert.Contains("Copy: a.aleksandrov@vtb.ru", log);
    }

    [Fact]
    public void RecoversFromMissingFiles()
    {
        var log = Run("2\n3\n1\nuser@alfa.com\n\n0\n");
        Assert.Contains("Ошибка загрузки правил", log);
        Assert.Contains("Ошибка чтения писем", log);
        Assert.Contains("Copy: v.vladislavovich@alfa.com", log);
    }

    [Fact]
    public void ReportsEmptyBatch()
    {
        File.WriteAllText(Path.Combine(_directory, "emails.json"), "[]");
        Assert.Contains("В файле нет писем", Run("3\n0\n"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("0\n2\n")]
    [InlineData("1\nclient@vtb.ru\n")]
    public void DoesNotProcessIncompleteInput(string commands) =>
        Assert.DoesNotContain("Письмо №1", Run(commands));
}
