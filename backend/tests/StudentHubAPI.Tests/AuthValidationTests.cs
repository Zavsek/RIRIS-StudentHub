using StudentHubAPI.Handlers;
using StudentHubAPI.Models;
using Xunit;

namespace StudentHubAPI.Tests;

public class AuthValidationTests
{
    [Fact]
    public void NormalizeEmail_TrimsAndLowercases()
    {
        Assert.Equal("ana@example.com", AuthValidation.NormalizeEmail("  Ana@Example.COM  "));
    }

    [Fact]
    public void Registration_AcceptsValidRequest()
    {
        var request = new RegisterRequest("ana@example.com", "Geslo123", "Ana");

        Assert.Null(AuthValidation.RegistrationError(request));
    }

    [Theory]
    [InlineData("", "Geslo123", "Ana", "E-pošta je obvezna.")]
    [InlineData("ana@example", "Geslo123", "Ana", "E-pošta ni veljavna.")]
    [InlineData("ana@example.com", "Abc123", "Ana", "Geslo mora imeti vsaj 8 znakov.")]
    [InlineData("ana@example.com", "GesloBrezStevilk", "Ana", "Geslo mora vsebovati črko in številko.")]
    [InlineData("ana@example.com", "Geslo123", " ", "Ime je obvezno.")]
    [InlineData("ana@example.com", "Geslo123", "A", "Ime mora imeti od 2 do 80 znakov.")]
    public void Registration_RejectsInvalidRequest(
        string email, string password, string name, string expectedError)
    {
        var request = new RegisterRequest(email, password, name);

        Assert.Equal(expectedError, AuthValidation.RegistrationError(request));
    }
}