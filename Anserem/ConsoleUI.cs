using Anserem.Models;
using Anserem.Readers;
using Anserem.Repositories;
using Anserem.Services;

namespace Anserem;

public sealed class ConsoleUI
{
    private readonly TextReader _input;
    private readonly TextWriter _output;
    private readonly string _dataDirectory;

    public ConsoleUI(TextReader input, TextWriter output, string dataDirectory)
    {
        _input = input;
        _output = output;
        _dataDirectory = dataDirectory;
    }

    public void Run()
    {
        _output.WriteLine("Anserem Email Processor");
        while (true)
        {
            string choice = ReadChoice();
            if (choice == "0")
            {
                return;
            }

            try
            {
                ProcessChoice(choice);
            }
            catch (EndOfStreamException ex)
            {
                _output.WriteLine(ex.Message);
                return;
            }
            catch (IOException ex)
            {
                _output.WriteLine($"Ошибка чтения писем. {ex.Message}");
            }
        }
    }

    private void ShowMenu()
    {
        _output.WriteLine("\n1. Ручной ввод + встроенные правила");
        _output.WriteLine("2. Ручной ввод + правила из rules.json");
        _output.WriteLine("3. Письма из emails.json + встроенные правила");
        _output.WriteLine("4. Письма из emails.json + правила из rules.json");
        _output.WriteLine("0. Выход");
        _output.Write("Ваш выбор: ");
    }

    private string ReadChoice()
    {
        while (true)
        {
            ShowMenu();
            string choice = _input.ReadLine()?.Trim() ?? "0";
            if (choice == "0" || choice == "1" || choice == "2" || choice == "3" || choice == "4")
            {
                return choice;
            }

            _output.WriteLine("Введите 1, 2, 3, 4 или 0.");
        }
    }

    private void ProcessChoice(string choice)
    {
        IDomainRuleRepository rules;
        try
        {
            rules = CreateRepository(choice);
        }
        catch (IOException ex)
        {
            _output.WriteLine($"Ошибка загрузки правил. {ex.Message}");
            return;
        }

        bool manual = choice == "1" || choice == "2";
        IEmailReader reader = CreateEmailReader(manual);
        var emails = reader.Read();
        if (!manual && emails.Count == 0)
        {
            _output.WriteLine("В файле нет писем.");
            return;
        }

        ProcessEmails(new EmailService(rules), emails);
    }

    private IDomainRuleRepository CreateRepository(string choice)
    {
        if (choice == "2" || choice == "4")
        {
            return new FileDomainRuleRepository(Path.Combine(_dataDirectory, "rules.json"));
        }

        return new InMemoryDomainRuleRepository();
    }

    private IEmailReader CreateEmailReader(bool manual)
    {
        if (manual)
        {
            return new ConsoleEmailReader(_input, _output);
        }

        return new JsonEmailReader(Path.Combine(_dataDirectory, "emails.json"));
    }

    private void ProcessEmails(EmailService service, IReadOnlyList<Email> emails)
    {
        for (int i = 0; i < emails.Count; i++)
        {
            _output.WriteLine($"\nПисьмо №{i + 1}");
            PrintEmail("До обработки", emails[i]);
            try
            {
                PrintEmail("После обработки", service.ProcessEmail(emails[i]));
            }
            catch (FormatException ex)
            {
                _output.WriteLine($"Ошибка обработки письма. {ex.Message}");
            }
        }
    }

    private void PrintEmail(string title, Email email)
    {
        _output.WriteLine($"{title}:");
        _output.WriteLine($"To: {email.To}");
        _output.WriteLine($"Copy: {email.Copy}");
    }
}
