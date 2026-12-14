using Anserem.Models;

namespace Anserem.Readers;

public interface IEmailReader
{
    IReadOnlyList<Email> Read();
}
