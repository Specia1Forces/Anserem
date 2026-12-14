using Anserem.Util;

namespace Anserem.Tests;

public class AddressTests
{
    [Theory]
    [InlineData("i.ivanov@tbank.ru")]
    [InlineData("user+tag@sub.my-bank.ru")]
    [InlineData("почта@пример.рф")]
    public void AcceptsValidAddresses(string address) => EmailValidator.ValidateAddress(address);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("a@@b.ru")]
    [InlineData("@abc.ru")]
    [InlineData("a@")]
    [InlineData("a b@example.org")]
    [InlineData("a@b..ru")]
    [InlineData("a@-abc.ru")]
    [InlineData("a@abc-.ru")]
    [InlineData("a@abc.ru.")]
    [InlineData("a..b@abc.ru")]
    [InlineData(".a@abc.ru")]
    [InlineData("a.@abc.ru")]
    [InlineData("a@abc.ru,b@abc.ru")]
    public void RejectsMalformedAddresses(string? address) =>
        Assert.Throws<FormatException>(() => EmailValidator.ValidateAddress(address));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("; ;;")]
    public void AcceptsEmptyField(string? field) =>
        Assert.Equal("", EmailAddressParser.Format(EmailAddressParser.Parse(field)));

    [Theory]
    [InlineData(" B@VTB.ru; ;a@alfa.com; B@VTB.ru; ", "B@VTB.ru; a@alfa.com;")]
    [InlineData("a@alfa.com;", "a@alfa.com")]
    public void FormatsInOriginalOrder(string field, string expected) =>
        Assert.Equal(expected, EmailAddressParser.Format(EmailAddressParser.Parse(field)));

    [Fact]
    public void ReportsBadRecipient()
    {
        var error = Assert.Throws<FormatException>(() => EmailAddressParser.Parse("a@alfa.com; invalid; b@vtb.ru;"));
        Assert.Contains("invalid", error.Message);
    }
}
