using Anserem.Util;

namespace Anserem.Models;

public sealed record DomainRule
{
    public string Domain { get; }
    public IReadOnlyList<string> Exceptions { get; }
    public IReadOnlyList<string> AdditionalAddresses { get; }

    public DomainRule(string domain, IReadOnlyList<string> exceptions,
        IReadOnlyList<string> additionalAddresses)
    {
        if (!EmailValidator.IsValidDomain(domain))
        {
            throw new FormatException("Некорректный домен в правиле.");
        }

        Domain = domain;
        Exceptions = CopyAddresses(exceptions);
        AdditionalAddresses = CopyAddresses(additionalAddresses);
    }

    private static IReadOnlyList<string> CopyAddresses(IReadOnlyList<string>? addresses)
    {
        if (addresses is null)
        {
            throw new FormatException("В правиле отсутствует список адресов.");
        }

        return EmailAddressParser.ValidateAndDeduplicate(addresses);
    }
}
