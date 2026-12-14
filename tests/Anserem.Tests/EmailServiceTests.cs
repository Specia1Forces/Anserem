using Anserem.Models;
using Anserem.Repositories;
using Anserem.Services;

namespace Anserem.Tests;

public class EmailServiceTests
{
    private readonly EmailService _service = new EmailService(new InMemoryDomainRuleRepository());

    [Theory]
    [InlineData("q.qweshnikov@batut.com; w.petrov@alfa.com;", "f.patit@buisness.com", "f.patit@buisness.com; v.vladislavovich@alfa.com;")]
    [InlineData("t.kogni@acl.com", "i.ivanov@tbank.ru", "i.ivanov@tbank.ru")]
    [InlineData("t.kogni@acl.com; i.ivanov@tbank.ru", "e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru", "e.gras@tbank.ru")]
    [InlineData("z.xcy@email.com", "p.rivet@email.com", "p.rivet@email.com")]
    [InlineData("other@mail.ru", "client@vtb.ru", "client@vtb.ru; a.aleksandrov@vtb.ru;")]
    [InlineData("client@TBANK.RU", "", "t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;")]
    [InlineData("client@mytbank.ru; user@sub.vtb.ru;", "", "")]
    [InlineData("t.tbankovich@TBANK.RU", "", "v.veronickovna@tbank.ru")]
    [InlineData("user@tbank.ru", "t.tbankovich@TBANK.RU", "t.tbankovich@TBANK.RU; v.veronickovna@tbank.ru;")]
    [InlineData("i.ivanov@TBANK.RU", "t.tbankovich@tbank.ru", "")]
    [InlineData("user@alfa.com", "s.sergeev@alfa.com; v.vladislavovich@ALFA.COM;", "s.sergeev@alfa.com")]
    [InlineData("i.ivanov@tbank.ru; client@alfa.com;", "t.tbankovich@tbank.ru", "v.vladislavovich@alfa.com")]
    [InlineData("user@alfa.com; client@vtb.ru;", "", "v.vladislavovich@alfa.com; a.aleksandrov@vtb.ru;")]
    [InlineData(null, null, "")]
    [InlineData("v.vladislavovich@alfa.com", "a.andreev@alfa.com", "a.andreev@alfa.com")]
    [InlineData("I.IVANOV@tbank.ru", "", "t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;")]
    [InlineData("a@mail.ru", "b@VTB.ru; b@vtb.ru;", "b@VTB.ru; a.aleksandrov@vtb.ru;")]
    public void ChangesOnlyCopy(string? to, string? copy, string expected)
    {
        var original = new Email("from@vtb.ru", to, copy, "i.ivanov@tbank.ru", "Тема", "Текст");
        var result = _service.ProcessEmail(original);

        Assert.NotSame(original, result);
        Assert.Equal(copy, original.Copy);
        Assert.Equal(original with { Copy = expected }, result);
    }

    [Fact]
    public void RejectsInvalidInput() =>
        Assert.Throws<FormatException>(() => _service.ProcessEmail(new Email(To: "bad")));

    [Fact]
    public void ProcessingThreeBanksTwiceDoesNotAddDuplicates()
    {
        var result = _service.ProcessEmail(new Email(To: "x@tbank.ru; x@alfa.com; x@vtb.ru;"));
        Assert.Equal("t.tbankovich@tbank.ru; v.veronickovna@tbank.ru; v.vladislavovich@alfa.com; a.aleksandrov@vtb.ru;", result.Copy);
        Assert.Equal(result, _service.ProcessEmail(result));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ExclusionWinsForSharedAddress(bool reverse)
    {
        var block = new DomainRule("a.ru", new string[] { "skip@a.ru" }, new string[] { "common@MAIL.RU" });
        var add = new DomainRule("b.ru", Array.Empty<string>(), new string[] { "common@mail.ru", "other@b.ru" });
        DomainRule[] rules = reverse
            ? new DomainRule[] { block, add }
            : new DomainRule[] { add, block };
        var custom = new EmailService(new Rules(rules));
        Assert.Equal("other@b.ru", custom.ProcessEmail(new Email(To: "skip@a.ru; user@b.ru;")).Copy);
    }

    [Fact]
    public void AddedRecipientsDoNotTriggerAnotherRule()
    {
        var custom = new EmailService(new Rules(new DomainRule[]
        {
            new DomainRule("first.ru", Array.Empty<string>(), new string[] { "a@second.ru" }),
            new DomainRule("second.ru", Array.Empty<string>(), new string[] { "b@second.ru" })
        }));
        Assert.Equal("a@second.ru", custom.ProcessEmail(new Email(To: "user@first.ru")).Copy);
    }

    private sealed class Rules : IDomainRuleRepository
    {
        private readonly DomainRule[] _rules;

        public Rules(DomainRule[] rules)
        {
            _rules = rules;
        }

        public IReadOnlyList<DomainRule> GetAll() => _rules;
    }
}
