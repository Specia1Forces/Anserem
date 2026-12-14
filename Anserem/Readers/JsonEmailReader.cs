using Anserem.Models;
using Anserem.Util;

namespace Anserem.Readers;

public sealed class JsonEmailReader : IEmailReader
{
    private readonly string _path;

    public JsonEmailReader(string path)
    {
        _path = path;
    }

    public IReadOnlyList<Email> Read() => JsonFiles.ReadList<Email>(_path);
}
