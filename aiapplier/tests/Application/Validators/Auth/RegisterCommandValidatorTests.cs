using AIJobCopilot.Application.Commands.Auth;
using AIJobCopilot.Application.Validators.Auth;
using FluentAssertions;
using Xunit;

namespace AIJobCopilot.Tests.Application.Validators.Auth;

public sealed class RegisterCommandValidatorTests
{
    private readonly RegisterCommandValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_Succeeds()
    {
        var command = new RegisterCommand("user@example.com", "Password1!", "John Doe");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("notanemail")]
    [InlineData("missing@")]
    public void Validate_InvalidEmail_Fails(string email)
    {
        var command = new RegisterCommand(email, "Password1!", "John Doe");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [Theory]
    [InlineData("short1!")]        // too short (7 chars)
    [InlineData("nouppercase1!")]  // no uppercase
    [InlineData("NOLOWERCASE1!")]  // no lowercase
    [InlineData("NoDigit!!")]      // no digit
    [InlineData("NoSpecial1")]     // no special char
    [InlineData("")]               // empty
    public void Validate_InvalidPassword_Fails(string password)
    {
        var command = new RegisterCommand("user@example.com", password, "John Doe");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Password");
    }

    [Fact]
    public void Validate_ValidPassword_Succeeds()
    {
        var command = new RegisterCommand("user@example.com", "V@lidP4ss!", "Jane");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_EmptyFullName_Fails()
    {
        var command = new RegisterCommand("user@example.com", "Password1!", "");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "FullName");
    }

    [Fact]
    public void Validate_FullNameTooLong_Fails()
    {
        var longName = new string('a', 201);
        var command = new RegisterCommand("user@example.com", "Password1!", longName);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "FullName");
    }
}
