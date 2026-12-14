using Anserem.Models;
using Anserem.Util;

namespace Anserem.Repositories;

public sealed class FileDomainRuleRepository : IDomainRuleRepository
{
    private readonly IReadOnlyList<DomainRule> _rules;

    public FileDomainRuleRepository(string path)
    {
        _rules = JsonFiles.ReadList<DomainRule>(path);
        var domains = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var rule in _rules)
        {
            if (!domains.Add(rule.Domain))
            {
                throw new IOException($"Повторяющийся домен {rule.Domain} в {path}.");
            }
        }
    }

    public IReadOnlyList<DomainRule> GetAll() => _rules;
}
