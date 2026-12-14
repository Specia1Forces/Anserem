using System.Text.Json;
using System.Text.Json.Serialization;

namespace Anserem.Util;

internal static class JsonFiles
{
    private static readonly JsonSerializerOptions _options = new JsonSerializerOptions()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    public static IReadOnlyList<T> ReadList<T>(string path) where T : class
    {
        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            if (document.RootElement.ValueKind != JsonValueKind.Array)
            {
                throw new FormatException("Ожидался массив объектов.");
            }

            var result = new List<T>();
            foreach (var item in document.RootElement.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object)
                {
                    throw new FormatException("Элемент массива должен быть объектом.");
                }

                var fields = new HashSet<string>();
                foreach (var field in item.EnumerateObject())
                {
                    if (!fields.Add(field.Name))
                    {
                        throw new FormatException($"Повторяющееся поле {field.Name}.");
                    }
                }

                var value = item.Deserialize<T>(_options)
                    ?? throw new FormatException($"Не удалось прочитать элемент массива №{result.Count + 1}.");

                result.Add(value);
            }
            return result.AsReadOnly();
        }
        catch (JsonException ex)
        {
            throw CreateReadException(path, ex);
        }
        catch (FormatException ex)
        {
            throw CreateReadException(path, ex);
        }
        catch (IOException ex)
        {
            throw CreateReadException(path, ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw CreateReadException(path, ex);
        }
    }

    private static IOException CreateReadException(string path, Exception cause)
    {
        return new IOException($"Не удалось прочитать {path}. {cause.Message}", cause);
    }
}
