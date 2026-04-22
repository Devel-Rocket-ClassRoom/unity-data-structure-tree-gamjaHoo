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

    private void Start()
    {
        bst = new BinarySearchTree<int, string>();
        foreach (var k in keys) bst.Add(k, k.ToString());
        Visualize();
    }

    private void Visualize()
    {
        foreach (var go in spawned) Destroy(go);
        spawned.Clear();

        var positions = layoutMode switch
        {
            LayoutMode.Pow        => ComputePow(bst.Root),
            LayoutMode.LevelOrder => ComputeLevelOrder(bst.Root),
            // _                     => ComputeInOrder(bst.Root),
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
        // 레벨별로 노드를 묶을 리스트
        // BFS용 큐, 루트 먼저 넣기
        var dict = new Dictionary<TreeNode<int, string>, Vector2>();
        var levels = new List<List<TreeNode<int, string>>>();
        var queue = new Queue<TreeNode<int, string>>();
        queue.Enqueue(root);

        // 큐가 빌 때까지 반복
        while (queue.Count > 0)
        {
            // 현재 레벨 노드 수를 미리 저장 (루프 중에 큐에 자식이 추가되므로)
            // 현재 레벨 노드들을 담을 리스트
            int Count = queue.Count;
            //var node = queue.Dequeue();
            var level = new List<TreeNode<int, string>>();

            for (int i = 0; i < Count; i++)
            {
                // 현재 레벨 노드 수만큼만 꺼내기
                var node = queue.Dequeue();
                // 꺼낸 노드를 현재 레벨 리스트에 추가
                level.Add(node);
                // 왼쪽 자식 있으면 큐에 추가
                if (node.Left != null)
                {
                    queue.Enqueue(node.Left);
                }
                // 오른쪽 자식 있으면 큐에 추가
                if (node.Right != null)
                {
                    queue.Enqueue(node.Right);
                }
                // 완성된 레벨 리스트를 levels에 추가
            }
            levels.Add(level);
        }
        // levels를 순회하며 각 레벨 노드들의 좌표 계산
        // 이 레벨 전체 너비의 절반 → startX (중앙 정렬)
        // 각 노드에 (startX + i * spacing, -depth * levelHeight) 배정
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
