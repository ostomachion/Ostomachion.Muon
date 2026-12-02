using System.Collections.Immutable;

namespace Muon;

/// <summary>An immutable Muon node with two ordered lists of child nodes.</summary>
public sealed class MuNode
{
    /// <summary>The label string exactly as supplied.</summary>
    public string Label { get; }

    public ImmutableArray<MuNode> Head { get; }

    public ImmutableArray<MuNode> Body { get; }

    public MuNode(string label, IEnumerable<MuNode>? head = null, IEnumerable<MuNode>? body = null)
    {
        ArgumentNullException.ThrowIfNull(label);

        Label = label;
        Head = CopyChildren(head, nameof(head));
        Body = CopyChildren(body, nameof(body));
    }

    private static ImmutableArray<MuNode> CopyChildren(IEnumerable<MuNode>? children, string parameterName)
    {
        if (children is null)
        {
            return [];
        }

        var result = ImmutableArray.CreateBuilder<MuNode>();

        foreach (MuNode child in children)
        {
            if (child is null)
            {
                throw new ArgumentException("A child list cannot contain null nodes.", parameterName);
            }

            result.Add(child);
        }

        return result.DrainToImmutable();
    }
}
