using System.Text.RegularExpressions;

namespace Anserem.Util;

public static class EmailValidator
{
    private static readonly Regex _localPart = new Regex(
        @"\A[\p{L}\p{N}!#$%&'*+/=?^_`{|}~.\-]+\z");

    private static readonly Regex _domainLabel = new Regex(
        @"\A[\p{L}\p{N}](?:[\p{L}\p{N}-]{0,61}[\p{L}\p{N}])?\z");

    public static bool IsValidDomain(string? domain)
    {
        if (string.IsNullOrEmpty(domain) || domain.Length > 253)
        {
            return false;
        }

        foreach (var label in domain.Split('.'))
        {
            if (!_domainLabel.IsMatch(label))
            {
                return false;
            }
        }
        return true;
    }

    public static void ValidateAddress(string? address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            throw new FormatException($"Некорректный адрес: {address}");
        }

        string[] parts = address.Split('@');
        if (parts.Length != 2)
        {
            throw new FormatException($"Некорректный адрес: {address}");
        }

        string name = parts[0];
        string domain = parts[1];
        if (!_localPart.IsMatch(name) || name.StartsWith('.') || name.EndsWith('.') ||
            name.Contains("..") || !IsValidDomain(domain))
        {
            throw new FormatException($"Некорректный адрес: {address}");
        }
    }
}
