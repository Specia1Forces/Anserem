namespace Anserem.Util;

public static class EmailAddressParser
{
    public static IReadOnlyList<string> Parse(string? field)
    {
        if (string.IsNullOrWhiteSpace(field))
        {
            return Array.Empty<string>();
        }

        var addresses = field.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return ValidateAndDeduplicate(addresses);
    }

    internal static IReadOnlyList<string> ValidateAndDeduplicate(IReadOnlyList<string> addresses)
    {
        var seen = new HashSet<string>();
        var result = new List<string>();
        foreach (var address in addresses)
        {
            EmailValidator.ValidateAddress(address);
            if (seen.Add(address))
            {
                result.Add(address);
            }
        }
        return result.AsReadOnly();
    }

    public static string Format(IReadOnlyList<string> addresses) =>
        string.Join("; ", addresses) + (addresses.Count > 1 ? ";" : "");
}
