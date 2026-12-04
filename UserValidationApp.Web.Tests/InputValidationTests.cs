using NUnit.Framework;
using UserValidationApp.Web.Utils;

namespace UserValidationApp.Web.Tests;

[TestFixture]
public sealed class InputValidationTests
{
    [Test]
    public void ContainsDangerousInput_DetectsSqlInjectionPatterns()
    {
        const string input = "'; DROP TABLE Users; --";

        Assert.That(InputValidator.ContainsDangerousInput(input), Is.True);
    }

    [Test]
    public void ContainsDangerousInput_DetectsScriptTags()
    {
        const string input = "<script>alert('XSS')</script>";

        Assert.That(InputValidator.ContainsDangerousInput(input), Is.True);
    }
}
