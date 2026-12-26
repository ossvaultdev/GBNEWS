using MCPSoftMaker.Core;

namespace MCPSoftMaker.Tests;

public class LegalTests
{
    [Fact]
    public void A_fresh_install_has_not_accepted_the_notice()
    {
        using var workspace = new TemporaryWorkspace();
        var legal = new LegalService(workspace.Folder);

        Assert.False(legal.LegalAccepted);
    }

    [Fact]
    public void The_accepted_notice_survives_a_restart()
    {
        using var workspace = new TemporaryWorkspace();

        var first = new LegalService(workspace.Folder);
        first.AcceptLegal();

        var second = new LegalService(workspace.Folder);
        Assert.True(second.LegalAccepted);
    }

    [Fact]
    public void A_reset_clears_the_accepted_notice()
    {
        using var workspace = new TemporaryWorkspace();
        var legal = new LegalService(workspace.Folder);
        Assert.False(legal.LegalAccepted);

        legal.AcceptLegal();
        Assert.True(legal.LegalAccepted);

        legal.Reset();
        Assert.False(legal.LegalAccepted);
    }
}
