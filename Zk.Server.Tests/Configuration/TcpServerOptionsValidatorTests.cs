using Microsoft.Extensions.Options;
using Zk.Server.Configuration;

namespace Zk.Server.Tests.Configuration;

/// <summary>
/// Verifies that TCP deployment settings preserve valid defaults and code-owned resource ceilings.
/// </summary>
[TestFixture]
public sealed class TcpServerOptionsValidatorTests
{
    private readonly TcpServerOptionsValidator validator = new();

    [Test]
    public void Default_options_are_valid()
    {
        ValidateOptionsResult result = validator.Validate(null, new TcpServerOptions());

        Assert.That(result.Succeeded, Is.True);
    }

    [TestCase("localhost")]
    [TestCase("")]
    public void Address_must_be_an_ip_address(string address)
    {
        var options = new TcpServerOptions { Address = address };

        ValidateOptionsResult result = validator.Validate(null, options);

        Assert.That(result.Failed, Is.True);
        Assert.That(result.FailureMessage, Does.Contain("Address"));
    }

    [TestCase(0)]
    [TestCase(65536)]
    public void Port_must_be_in_the_tcp_port_range(int port)
    {
        var options = new TcpServerOptions { Port = port };

        ValidateOptionsResult result = validator.Validate(null, options);

        Assert.That(result.Failed, Is.True);
        Assert.That(result.FailureMessage, Does.Contain("Port"));
    }

    [Test]
    public void Resource_limits_cannot_exceed_code_owned_safety_ceilings()
    {
        var options = new TcpServerOptions
        {
            Backlog = TcpServerOptions.ABSOLUTE_MAX_BACKLOG + 1,
            MaxConcurrentClients = TcpServerOptions.ABSOLUTE_MAX_CONCURRENT_CLIENTS + 1,
            MaxFrameLength = TcpServerOptions.ABSOLUTE_MAX_FRAME_LENGTH + 1,
            FrameTimeout = TcpServerOptions.ABSOLUTE_MAX_FRAME_TIMEOUT + TimeSpan.FromSeconds(1),
        };

        ValidateOptionsResult result = validator.Validate(null, options);

        Assert.Multiple(() =>
        {
            Assert.That(result.Failed, Is.True);
            Assert.That(result.Failures?.Count(), Is.EqualTo(4));
        });
    }
}
