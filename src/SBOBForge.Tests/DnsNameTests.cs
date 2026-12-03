using SBOBForge.Core.Model;
using Xunit;

namespace SBOBForge.Tests;

/// <summary>
/// Shared DNS-constant normalization (TDS 7.2 "DNS constants", SBOB-Forge #61):
/// lowercase invariant, IDN → punycode, FQDN trailing dot stripped — applied at
/// the pipeline classification seam so every catalog converges byte-identically.
/// </summary>
public class DnsNameTests
{
    [Theory]
    [InlineData("", "")]
    [InlineData("api.example.com", "api.example.com")]
    [InlineData("API.Example.COM", "api.example.com")]
    [InlineData("  Api.Example.Com  ", "api.example.com")]
    [InlineData("api.example.com.", "api.example.com")]
    public void AsciiHostsLowercaseAndStripTrailingDot(string input, string expected)
    {
        Assert.Equal(expected, DnsName.Normalize(input));
    }

    [Fact]
    public void MixedCaseIdnFoldsToPunycode()
    {
        // Bücher.Example exercises both halves of the contract at once:
        // case folding (B → b) and IDNA punycode (bücher → xn--bcher-kva).
        Assert.Equal("xn--bcher-kva.example", DnsName.Normalize("Bücher.Example"));
    }

    [Fact]
    public void IdnLowercaseIsIdempotent()
    {
        Assert.Equal("xn--bcher-kva.example", DnsName.Normalize("xn--bcher-kva.Example"));
        Assert.Equal("xn--bcher-kva.example", DnsName.Normalize("xn--bcher-kva.example"));
    }

    [Fact]
    public void IdnTrailingDotStripped()
    {
        Assert.Equal("xn--bcher-kva.example", DnsName.Normalize("Bücher.Example."));
    }

    [Fact]
    public void UnderscoreLabelDegradesToLowercasedConstant()
    {
        // std3 ASCII rules reject the underscore label; the host is still a
        // constant, so it degrades to plain lowercasing, never quarantine.
        Assert.Equal("my_host.example.com", DnsName.Normalize("My_Host.Example.Com"));
    }

    [Fact]
    public void NullHostStaysEmpty()
    {
        Assert.Equal("", DnsName.Normalize(null));
    }
}
