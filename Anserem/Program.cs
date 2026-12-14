using System.Text;
using Anserem;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = new UTF8Encoding(false);
var dataDirectory = Directory.Exists("data") ? "data" : Path.Combine(AppContext.BaseDirectory, "data");
new ConsoleUI(Console.In, Console.Out, dataDirectory).Run();
