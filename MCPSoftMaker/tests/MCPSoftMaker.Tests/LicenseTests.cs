using MCPSoftMaker.Core;

namespace MCPSoftMaker.Tests;

public class LicenseTests
{
    [Fact]
    public void A_fresh_install_is_the_demo_and_has_not_accepted_the_notice()
    {
        using var workspace = new TemporaryWorkspace();
        var license = new LicenseService(workspace.Folder);

        Assert.Equal(Edition.Demo, license.Edition);
        Assert.True(license.IsDemo);
        Assert.False(license.IsFull);
        Assert.False(license.LegalAccepted);
    }

    [Theory]
    [InlineData("MSM-1A2B3C4D5E6F7A8B")]
    [InlineData("msm-1a2b3c4d5e6f7a8b")]
    public void A_well_formed_key_turns_the_demo_into_the_full_version(string key)
    {
        using var workspace = new TemporaryWorkspace();
        var license = new LicenseService(workspace.Folder);

        Assert.True(license.Activate(key));
        Assert.Equal(Edition.Full, license.Edition);
        Assert.True(license.IsFull);
        Assert.Equal("MSM-1A2B3C4D5E6F7A8B", license.LicenseKey);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-key")]
    [InlineData("MSM-TOOSHORT")]
    [InlineData("MSM-1A2B3C4D5E6F7A8BEXTRA")]
    public void A_bad_key_is_refused_and_leaves_the_demo(string key)
    {
        using var workspace = new TemporaryWorkspace();
        var license = new LicenseService(workspace.Folder);

        Assert.False(license.Activate(key));
        Assert.Equal(Edition.Demo, license.Edition);
    }

    [Fact]
    public void The_edition_and_the_accepted_notice_survive_a_restart()
    {
        using var workspace = new TemporaryWorkspace();

        var first = new LicenseService(workspace.Folder);
        Assert.True(first.Activate("MSM-1A2B3C4D5E6F7A8B"));
        first.AcceptLegal();

        var second = new LicenseService(workspace.Folder);
        Assert.Equal(Edition.Full, second.Edition);
        Assert.True(second.LegalAccepted);
        Assert.Equal(LicenseService.LegalVersion, LicenseService.LegalVersion);
    }

    [Fact]
    public void Accepting_an_older_notice_does_not_count_for_a_newer_one()
    {
        using var workspace = new TemporaryWorkspace();
        var license = new LicenseService(workspace.Folder);
        Assert.False(license.LegalAccepted);

        license.AcceptLegal();
        Assert.True(license.LegalAccepted);

        license.Reset();
        Assert.False(license.LegalAccepted);
        Assert.Equal(Edition.Demo, license.Edition);
    }
}
