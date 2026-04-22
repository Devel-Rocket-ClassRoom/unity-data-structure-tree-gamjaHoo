using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

public class BSTVisualizer : MonoBehaviour
{
    public enum LayoutMode { Pow, LevelOrder, InOrder }

    public LayoutMode layoutMode = LayoutMode.InOrder;
    public float levelHeight = 5f;
    public float nodeSpacing = 3f;
    public float powInitialHalfWidth = 6f;
    public GameObject nodePrefab;
    public int[] keys = { 50, 30, 70, 20, 40, 60, 80 };

    private BinarySearchTree<int, string> bst;
    private List<GameObject> spawned = new();
    private LayoutMode lastLayoutMode;

    private void Start()
    {
        bst = new BinarySearchTree<int, string>();
        foreach (var k in keys) bst.Add(k, k.ToString());
        lastLayoutMode = layoutMode;
        Visualize();
    }

    private void Update()
    {
        if (layoutMode != lastLayoutMode)
        {
            lastLayoutMode = layoutMode;
            Visualize();
        }
    }

    private void Visualize()
    {
        foreach (var go in spawned) Destroy(go);
        spawned.Clear();

        var positions = layoutMode switch
        {
            LayoutMode.Pow        => ComputePow(bst.Root),
            LayoutMode.LevelOrder => ComputeLevelOrder(bst.Root),
            _                     => ComputeInOrder(bst.Root),
        };

        DrawEdges(bst.Root, positions);
        foreach (var kvp in positions) SpawnNode(kvp.Key, kvp.Value);
    }

    private Dictionary<TreeNode<int, string>, Vector2> ComputePow(TreeNode<int, string> root)
    {
        var dict = new Dictionary<TreeNode<int, string>, Vector2>();
        PlacePow(dict, root, 0f, 0, powInitialHalfWidth);
        return dict;
    }

    private void PlacePow(Dictionary<TreeNode<int, string>, Vector2> dict, TreeNode<int, string> node, float x, int depth, float half)
    {
        if (node == null) return;
        dict[node] = new Vector2(x, -depth * levelHeight);
        PlacePow(dict, node.Left,  x - half, depth + 1, half / 2f);
        PlacePow(dict, node.Right, x + half, depth + 1, half / 2f);
    }

    private Dictionary<TreeNode<int, string>, Vector2> ComputeLevelOrder(TreeNode<int, string> root)
    {
        // �������� ��带 ���� ����Ʈ
        // BFS�� ť, ��Ʈ ���� �ֱ�
        var dict = new Dictionary<TreeNode<int, string>, Vector2>();
        var levels = new List<List<TreeNode<int, string>>>();
        var queue = new Queue<TreeNode<int, string>>();
        queue.Enqueue(root);

        // ť�� �� ������ �ݺ�
        while (queue.Count > 0)
        {
            // ���� ���� ��� ���� �̸� ���� (���� �߿� ť�� �ڽ��� �߰��ǹǷ�)
            // ���� ���� ������ ���� ����Ʈ
            int Count = queue.Count;
            //var node = queue.Dequeue();
            var level = new List<TreeNode<int, string>>();

            for (int i = 0; i < Count; i++)
            {
                // ���� ���� ��� ����ŭ�� ������
                var node = queue.Dequeue();
                // ���� ��带 ���� ���� ����Ʈ�� �߰�
                level.Add(node);
                // ���� �ڽ� ������ ť�� �߰�
                if (node.Left != null)
                {
                    queue.Enqueue(node.Left);
                }
                // ������ �ڽ� ������ ť�� �߰�
                if (node.Right != null)
                {
                    queue.Enqueue(node.Right);
                }
                // �ϼ��� ���� ����Ʈ�� levels�� �߰�
            }
            levels.Add(level);
        }
        // levels�� ��ȸ�ϸ� �� ���� ������ ��ǥ ���
        // �� ���� ��ü �ʺ��� ���� �� startX (�߾� ����)
        // �� ��忡 (startX + i * spacing, -depth * levelHeight) ����
        Debug.Log(levels.Count);
        for (int j = 0; j < levels.Count; j++)
        {
            var level = levels[j];
            float startX = 0f;//-(level.Count - 1) * nodeSpacing / 2f;
            for (int i = 0; i < level.Count; i++)
                dict[level[i]] = new Vector2(startX + i * nodeSpacing, -j * levelHeight);
        }
        return dict;
    }

    private Dictionary<TreeNode<int, string>, Vector2> ComputeInOrder(TreeNode<int, string> root)
    {
        var dict = new Dictionary<TreeNode<int, string>, Vector2>();
        int xIndex = 0;
        PlaceInOrder(dict, root, 0, ref xIndex);
        return dict;
    }

    private void PlaceInOrder(Dictionary<TreeNode<int, string>, Vector2> dict, TreeNode<int, string> node, int depth, ref int xIndex)
    {
        if (node == null) return;
        PlaceInOrder(dict, node.Left, depth + 1, ref xIndex);
        dict[node] = new Vector2(xIndex * nodeSpacing, -depth * levelHeight);
        xIndex++;
        PlaceInOrder(dict, node.Right, depth + 1, ref xIndex);
    }

    private void SpawnNode(TreeNode<int, string> node, Vector2 pos)
    {
        var nodeObject = Instantiate(nodePrefab, new Vector3(pos.x, pos.y, 0f), Quaternion.identity, transform);
        nodeObject.name = $"Node_{node.Key}";
        nodeObject.GetComponentInChildren<TextMeshPro>().text = node.Key.ToString();
        spawned.Add(nodeObject);
    }

    private void DrawEdges(TreeNode<int, string> node, Dictionary<TreeNode<int, string>, Vector2> positions)
    {
        if (node == null) return;
        if (node.Left  != null) { DrawLine(positions[node], positions[node.Left]);  DrawEdges(node.Left,  positions); }
        if (node.Right != null) { DrawLine(positions[node], positions[node.Right]); DrawEdges(node.Right, positions); }
    }

    private void DrawLine(Vector2 from, Vector2 to)
    {
        var edge = new GameObject("Edge");
        edge.transform.SetParent(transform);
        spawned.Add(edge);

        var lr = edge.AddComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.positionCount = 2;
        lr.SetPosition(0, new Vector3(from.x, from.y, 0.1f));
        lr.SetPosition(1, new Vector3(to.x,   to.y,   0.1f));
        lr.startWidth = lr.endWidth = 0.05f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
    }
}
