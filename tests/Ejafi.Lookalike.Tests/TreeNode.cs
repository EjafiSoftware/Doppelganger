namespace Ejafi.Lookalike.Tests;

public sealed class TreeNode
{
    public string Name { get; set; } = string.Empty;

    public TreeNode? Parent { get; set; }

    public List<TreeNode> Children { get; } = [];
}
