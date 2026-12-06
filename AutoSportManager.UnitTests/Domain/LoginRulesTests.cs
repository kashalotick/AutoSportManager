using AutoSportManager.Web.Domain;

namespace AutoSportManager.UnitTests.Domain;

public class LoginRulesTests
{
    [Theory]
    [InlineData("abc")]                            // min length 3
    [InlineData("abcdefghijabcdefghijabcdefghij")] // max length 30
    [InlineData("team_a")]
    [InlineData("Team-A.2")]
    public void IsValidLogin_ValidLogin_ReturnsTrue(string login)
    {
        var res =  LoginRules.IsValidLogin(login);
        Assert.True(res);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]                              // 2 chars
    [InlineData("abcdefghijabcdefghijabcdefghijk")] // 31 chars
    [InlineData("team a")]                          // space
    [InlineData("team@a")]
    [InlineData("команда")]                         // non-Latin letters
    public void IsValidLogin_InvalidLogin_ReturnsFalse(string login)
    {
        var res =  LoginRules.IsValidLogin(login);
        Assert.False(res);
    }

    [Fact]
    public void IsValidLogin_Null_ReturnsFalse()
    {
        var res =  LoginRules.IsValidLogin(null);
        Assert.False(res);    
    }

    [Theory]
    [InlineData("Passw0rd")]  // exactly 8
    [InlineData("Passw0rd!")]
    public void IsValidPassword_EightOrMoreChars_ReturnsTrue(string password)
    {
        var res =  LoginRules.IsValidPassword(password);
        Assert.True(res);
        
    }

    [Theory]
    [InlineData("")]
    [InlineData("Passw0r")]   // 7
    public void IsValidPassword_ShorterThanEight_ReturnsFalse(string password)
    {
        var res =  LoginRules.IsValidPassword(password);
        Assert.False(res);
        
    }
}
