namespace Anserem.Models;

public sealed record Email(
    string? From = null,
    string? To = null,
    string? Copy = null,
    string? BlindCopy = null,
    string? Title = null,
    string? Body = null);
