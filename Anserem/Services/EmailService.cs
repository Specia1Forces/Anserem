using Anserem.Models;
using Anserem.Repositories;
using Anserem.Util;

namespace Anserem.Services;

public sealed class EmailService
{
    private readonly IDomainRuleRepository _repository;

    public EmailService(IDomainRuleRepository repository)
    {
        _repository = repository;
    }

    public Email ProcessEmail(Email email)
    {
        ArgumentNullException.ThrowIfNull(email);
        var to = EmailAddressParser.Parse(email.To);
        var copy = EmailAddressParser.Parse(email.Copy);

        // Только исходные получатели активируют правила.
        var recipients = new HashSet<string>();
        var domains = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        CollectRecipients(to, recipients, domains);
        CollectRecipients(copy, recipients, domains);

        var excluded = new HashSet<string>();
        var candidates = new List<string>(copy);
        ApplyRules(recipients, domains, candidates, excluded);

        var result = FilterAddresses(candidates, excluded);
        return email with { Copy = EmailAddressParser.Format(result) };
    }

    private void ApplyRules(HashSet<string> recipients, HashSet<string> domains,
        List<string> candidates, HashSet<string> excluded)
    {
        foreach (var rule in _repository.GetAll())
        {
            if (!domains.Contains(rule.Domain))
            {
                continue;
            }

            if (ContainsException(rule, recipients))
            {
                foreach (var address in rule.AdditionalAddresses)
                {
                    excluded.Add(AddressKey(address));
                }
            }
            else
            {
                foreach (var address in rule.AdditionalAddresses)
                {
                    if (!recipients.Contains(AddressKey(address)))
                    {
                        candidates.Add(address);
                    }
                }
            }
        }
    }

    private static List<string> FilterAddresses(List<string> candidates, HashSet<string> excluded)
    {
        // Исключение действует и на исходную копию, и на добавления других правил.
        var result = new List<string>();
        var seen = new HashSet<string>();
        foreach (var address in candidates)
        {
            var key = AddressKey(address);
            if (!excluded.Contains(key) && seen.Add(key))
            {
                result.Add(address);
            }
        }
        return result;
    }

    private static void CollectRecipients(IReadOnlyList<string> addresses,
        HashSet<string> recipients, HashSet<string> domains)
    {
        foreach (var address in addresses)
        {
            var key = AddressKey(address);
            recipients.Add(key);
            domains.Add(key.Substring(key.IndexOf('@') + 1));
        }
    }

    private static bool ContainsException(DomainRule rule, HashSet<string> recipients)
    {
        foreach (var address in rule.Exceptions)
        {
            if (recipients.Contains(AddressKey(address)))
            {
                return true;
            }
        }
        return false;
    }

    private static string AddressKey(string address)
    {
        int start = address.IndexOf('@') + 1;
        return address.Substring(0, start) + address.Substring(start).ToLowerInvariant();
    }
}
