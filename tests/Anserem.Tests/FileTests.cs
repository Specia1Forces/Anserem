using Anserem.Models;
using Anserem.Readers;
using Anserem.Repositories;
using Anserem.Services;

namespace Anserem.Tests;

public class FileTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory().FullName;
    private string PathToFile => Path.Combine(_directory, "input.json");
    private static string Fixture(string name) =>
        Path.Combine(AppContext.BaseDirectory, "Fixtures", name);

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    [Fact]
    public void FileRulesMatchBuiltInRules()
    {
        var file = new FileDomainRuleRepository(Fixture("rules.json")).GetAll();
        var builtIn = new InMemoryDomainRuleRepository().GetAll();
        Assert.Equal(3, file.Count);
        Assert.Equal(builtIn.Count, file.Count);
        for (int i = 0; i < file.Count; i++)
        {
            var a = file[i];
            var b = builtIn[i];
            Assert.Equal(a.Domain, b.Domain);
            Assert.Equal(a.Exceptions, b.Exceptions);
            Assert.Equal(a.AdditionalAddresses, b.AdditionalAddresses);
        }
    }

    [Fact]
    public void RulesAreReadOnlySnapshots()
    {
        string[] exceptions = { "skip@example.org" };
        string[] addresses = { "z@example.org", "a@example.org", "z@example.org" };
        var rule = new DomainRule("example.org", exceptions, addresses);
        exceptions[0] = addresses[0] = "changed@example.org";
        Assert.Equal("skip@example.org", Assert.Single(rule.Exceptions));
        Assert.Equal(new string[] { "z@example.org", "a@example.org" }, rule.AdditionalAddresses);
    }

    [Fact]
    public void RulesLoadedOnce()
    {
        File.Copy(Fixture("rules.json"), PathToFile);
        var repository = new FileDomainRuleRepository(PathToFile);
        File.WriteAllText(PathToFile, "[]");
        Assert.Equal(3, repository.GetAll().Count);
        Assert.Empty(new FileDomainRuleRepository(PathToFile).GetAll());
    }

    [Fact]
    public void ProcessesFourExamplesInSequence()
    {
        var service = new EmailService(new FileDomainRuleRepository(Fixture("rules.json")));
        var letters = new JsonEmailReader(Fixture("emails.json")).Read();
        var copies = new List<string?>();
        foreach (var letter in letters)
        {
            copies.Add(service.ProcessEmail(letter).Copy);
        }

        Assert.Equal(new string[] { "f.patit@buisness.com; v.vladislavovich@alfa.com;",
            "i.ivanov@tbank.ru", "e.gras@tbank.ru", "p.rivet@email.com" },
            copies);
    }

    [Fact]
    public void ReadsAllFieldsAndReloads()
    {
        File.WriteAllText(PathToFile, """
            [{"from":"x","to":"a@b.ru; c@d.ru;","copy":"","blindCopy":"b","title":"Тема","body":"Текст"}]
            """);
        var reader = new JsonEmailReader(PathToFile);
        Assert.Equal(new Email("x", "a@b.ru; c@d.ru;", "", "b", "Тема", "Текст"), Assert.Single(reader.Read()));
        File.WriteAllText(PathToFile, "[]");
        Assert.Empty(reader.Read());
    }

    [Fact]
    public void ReportsMissingFiles()
    {
        Assert.Throws<IOException>(() => new FileDomainRuleRepository(PathToFile));
        Assert.Throws<IOException>(() => new JsonEmailReader(PathToFile).Read());
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{}")]
    [InlineData("null")]
    [InlineData("[null]")]
    [InlineData("[] []")]
    [InlineData("[{\"domain\":123,\"exceptions\":[],\"additionalAddresses\":[]}]")]
    [InlineData("[{\"domain\":true,\"exceptions\":[],\"additionalAddresses\":[]}]")]
    [InlineData("[{\"domain\":1.5,\"exceptions\":[],\"additionalAddresses\":[]}]")]
    [InlineData("[{\"domain\":\"example.org\",\"exceptions\":[]}]")]
    [InlineData("[{\"domain\":\" \",\"exceptions\":[],\"additionalAddresses\":[]}]")]
    [InlineData("[{\"domain\":\"example.org\",\"exceptions\":[],\"additionalAddresses\":[\"bad\"]}]")]
    [InlineData("[{\"domain\":\"example.org\",\"exceptions\":[],\"additionalAddresses\":[]},{\"domain\":\"EXAMPLE.ORG\",\"exceptions\":[],\"additionalAddresses\":[]}]")]
    [InlineData("[{\"domain\":\"test.ru\",\"exceptions\":[],\"additionalAddresses\":[null]}]")]
    public void RejectsInvalidRules(string json)
    {
        File.WriteAllText(PathToFile, json);
        var error = Assert.Throws<IOException>(() => new FileDomainRuleRepository(PathToFile));
        Assert.Contains(PathToFile, error.Message);
    }

    [Theory]
    [InlineData("[")]
    [InlineData("{}")]
    [InlineData("null")]
    [InlineData("[null]")]
    [InlineData("[] []")]
    [InlineData("[{\"to\":[]}]")]
    [InlineData("[{\"copy\":42}]")]
    [InlineData("[{\"to\":\"a\",\"to\":\"b\"}]")]
    [InlineData("[{\"typo\":\"\"}]")]
    public void RejectsInvalidEmails(string json)
    {
        File.WriteAllText(PathToFile, json);
        var error = Assert.Throws<IOException>(() => new JsonEmailReader(PathToFile).Read());
        Assert.Contains(PathToFile, error.Message);
    }
}
