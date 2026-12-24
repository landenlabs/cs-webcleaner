// Copyright (c) 2026 LanDen Labs - Dennis Lang

namespace WebCleanerNS;

/// <summary>
/// Shows paths as a tree. The Tag of a node is its full path, or the URL it was added for.
/// </summary>
internal sealed class PathTree(TreeView treeView)
{
    // TreeNodeCollection.Find is a linear search, which is too slow for directories with thousands of files.
    private readonly Dictionary<string, TreeNode> _nodes = new(StringComparer.Ordinal);

    public void Clear(string rootText)
    {
        treeView.BeginUpdate();
        treeView.Nodes.Clear();
        _nodes.Clear();
        _nodes[""] = treeView.Nodes.Add(rootText);
        treeView.EndUpdate();
    }

    /// <summary>Add a path separated by slashes, with the directories it needs.</summary>
    public void Add(string path, string? tag = null, Color? color = null)
    {
        path = path.TrimEnd('/');
        if (path.Length == 0)
            return;
        TreeNode node = GetOrAdd(path);
        if (tag is not null)
            node.Tag = tag;
        if (color is { } value)
            node.BackColor = value;
    }

    private TreeNode GetOrAdd(string path)
    {
        if (_nodes.TryGetValue(path, out TreeNode? node))
            return node;
        int slash = path.LastIndexOf('/');
        TreeNode parent = GetOrAdd(slash < 0 ? "" : path[..slash]);
        node = parent.Nodes.Add(path[(slash + 1)..]);
        node.Tag = path;
        _nodes[path] = node;
        return node;
    }

    /// <summary>Show one more level.</summary>
    public static void OpenLevel(TreeView treeView)
    {
        treeView.BeginUpdate();
        foreach (TreeNode root in treeView.Nodes)
            Open(root, OpenDepth(root) + 1);
        treeView.EndUpdate();

        static void Open(TreeNode node, int levels)
        {
            if (levels == 0)
                return;
            node.Expand();
            foreach (TreeNode child in node.Nodes)
                Open(child, levels - 1);
        }
    }

    /// <summary>Hide the deepest visible level.</summary>
    public static void CloseLevel(TreeView treeView)
    {
        treeView.BeginUpdate();
        foreach (TreeNode root in treeView.Nodes)
            Close(root, OpenDepth(root) - 1);
        treeView.EndUpdate();

        static void Close(TreeNode node, int levels)
        {
            if (!node.IsExpanded)
                return;
            if (levels <= 0)
                node.Collapse(ignoreChildren: false);
            else
                foreach (TreeNode child in node.Nodes)
                    Close(child, levels - 1);
        }
    }

    /// <summary>Combine directories that only hold one item with that item: "a", "b", "c.txt" becomes "a/b/c.txt".</summary>
    public static void CollapseSingle(TreeView treeView)
    {
        treeView.BeginUpdate();
        foreach (TreeNode root in treeView.Nodes)
            foreach (TreeNode child in root.Nodes)
                Collapse(child);
        treeView.EndUpdate();

        static void Collapse(TreeNode node)
        {
            while (node.Nodes.Count == 1)
            {
                TreeNode child = node.Nodes[0];
                TreeNode[] grandchildren = [.. child.Nodes.Cast<TreeNode>()];
                node.Text += "/" + child.Text;
                node.Tag = child.Tag;
                node.BackColor = child.BackColor;
                child.Nodes.Clear();
                child.Remove();
                node.Nodes.AddRange(grandchildren);
            }
            foreach (TreeNode child in node.Nodes)
                Collapse(child);
        }
    }

    private static int OpenDepth(TreeNode node) =>
        !node.IsExpanded ? 0 : 1 + node.Nodes.Cast<TreeNode>().Select(OpenDepth).DefaultIfEmpty().Max();
}
