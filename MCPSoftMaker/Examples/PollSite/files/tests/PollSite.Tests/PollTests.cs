using PollSite;
using Xunit;

namespace PollSite.Tests;

public class PollTests
{
    [Fact]
    public void Each_vote_is_counted_and_announced()
    {
        var (poll, announced) = (new Poll(), 0);
        poll.Changed += () => announced++;
        poll.Vote("C#");
        poll.Vote("C#");
        poll.Vote("Java");
        Assert.Equal(3, announced);
        Assert.Equal(2, poll.Results().Single(r => r.Choice == "C#").Votes);
        Assert.Equal(1, poll.Results().Sum(r => r.Share), 9);
        Assert.Throws<ArgumentException>(() => poll.Vote("Latin"));
    }
}
