using Anserem.Models;

namespace Anserem.Repositories;

public sealed class InMemoryDomainRuleRepository : IDomainRuleRepository
{
    private static readonly IReadOnlyList<DomainRule> _rules = new List<DomainRule>
    {
        new DomainRule("tbank.ru",
            new[] { "i.ivanov@tbank.ru" },
            new[] { "t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru" }),
        new DomainRule("alfa.com",
            new[] { "s.sergeev@alfa.com", "a.andreev@alfa.com" },
            new[] { "v.vladislavovich@alfa.com" }),
        new DomainRule("vtb.ru",
            Array.Empty<string>(),
            new[] { "a.aleksandrov@vtb.ru" })
    }.AsReadOnly();

    public IReadOnlyList<DomainRule> GetAll() => _rules;
}
