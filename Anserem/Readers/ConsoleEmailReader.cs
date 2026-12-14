using Anserem.Models;
using Anserem.Util;

namespace Anserem.Readers;

public sealed class ConsoleEmailReader : IEmailReader
{
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public ConsoleEmailReader(TextReader input, TextWriter output)
    {
        _input = input;
        _output = output;
    }

    public IReadOnlyList<Email> Read()
    {
        _output.WriteLine("Разделяйте адреса точкой с запятой. Copy можно оставить пустым.");
        _output.WriteLine("Введите 0 в любом поле для возврата в меню.");
        var to = ReadField("To");
        if (to == null)
        {
            return Array.Empty<Email>();
        }
        var copy = ReadField("Copy");
        if (copy == null)
        {
            return Array.Empty<Email>();
        }
        return new List<Email> { new Email("", to, copy, "", "", "") };
    }

    private string? ReadField(string field)
    {
        while (true)
        {
            _output.Write($"Введите {field}: ");
            var value = _input.ReadLine() ?? throw new EndOfStreamException($"Ввод завершён до заполнения поля {field}");
            if (value.Trim() == "0")
            {
                return null;
            }
            try
            {
                EmailAddressParser.Parse(value);
                return value;
            }
            catch (FormatException ex)
            {
                _output.WriteLine($"{ex.Message}. Повторите ввод {field} или введите 0 для возврата.");
            }
        }
    }
}
