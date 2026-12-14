using Anserem.Models;

namespace Anserem.Repositories;

public interface IDomainRuleRepository
{
    IReadOnlyList<DomainRule> GetAll();
}
