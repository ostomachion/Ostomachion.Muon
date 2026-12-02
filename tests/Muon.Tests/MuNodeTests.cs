using Xunit;

namespace Muon.Tests;

public sealed class MuNodeTests
{
    [Fact]
    public void ChildListsDefaultToEmpty()
    {
        var node = new MuNode("leaf");

        Assert.Empty(node.Head);
        Assert.Empty(node.Body);
    }

    [Fact]
    public void ChildListsKeepOrderAndDuplicatesAndTakeSnapshots()
    {
        var first = new MuNode("first");
        var second = new MuNode("second");
        var head = new List<MuNode> { first, second, first };
        MuNode[] body = [second, first];

        var node = new MuNode("parent", head, body);
        head.Clear();
        body[0] = first;

        Assert.Collection(node.Head, child => Assert.Same(first, child),
            child => Assert.Same(second, child), child => Assert.Same(first, child));
        Assert.Collection(node.Body, child => Assert.Same(second, child),
            child => Assert.Same(first, child));
    }

    [Fact]
    public void ChildListsRejectNullNodes()
    {
        Assert.Throws<ArgumentException>("head", () => new MuNode("parent", head: [null!]));
        Assert.Throws<ArgumentException>("body", () => new MuNode("parent", body: [null!]));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \t\r\n ")]
    [InlineData("2 / Café 😀")]
    [InlineData("Cafe\u0301")]
    [InlineData("before\0after")]
    public void PreservesLabelExactly(string label)
    {
        Assert.Equal(label, new MuNode(label).Label);
    }

    [Fact]
    public void PreservesUnpairedSurrogateInLabel()
    {
        const string label = "node\uD800";

        Assert.Equal(label, new MuNode(label).Label);
    }

    [Fact]
    public void RequiresALabelString()
    {
        Assert.Throws<ArgumentNullException>("label", () => new MuNode(null!));
    }
}
