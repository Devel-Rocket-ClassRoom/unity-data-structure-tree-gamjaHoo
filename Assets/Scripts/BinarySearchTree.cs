using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
public class BinarySearchTree<TKey, TValue> : IDictionary<TKey, TValue> where TKey : IComparable<TKey>
{
    protected TreeNode<TKey, TValue> root;

    public TreeNode<TKey, TValue> Root => root;

    public BinarySearchTree()
    {
        root = null;
    }
    public TValue this[TKey key] 
    {
        get
        {
            if(TryGetValue(key, out TValue value))
            {
                return value;
            }
            else
            {
                throw new KeyNotFoundException($"키 {key} 가 없습니다.");
            }
        }
        set => root = AddOrUpdate(root, key, value);
    }

    public ICollection<TKey> Keys => InOrderTraversal().Select(kvp => kvp.Key).ToList();

    public ICollection<TValue> Values => InOrderTraversal().Select((kvp) => kvp.Value).ToList();

    public int Count => CountNodes(root);

    protected virtual int CountNodes(TreeNode<TKey, TValue> node)
    {
        if (node == null)
            return 0;

        return 1 + CountNodes(node.Left) + CountNodes(node.Right);
    }

    public bool IsReadOnly => false;

    public void Add(TKey key, TValue value)
    {
        root = Add(root, key, value);
    }

    public void Add(KeyValuePair<TKey, TValue> item)
    {
        Add(item.Key, item.Value);
    }

    protected virtual TreeNode<TKey, TValue> Add(TreeNode<TKey, TValue> node, TKey key, TValue value)
    {
        if (node == null)
        {
            // root가 null인 상황에도, 마지막 자리 찾은 상황에도 얘로 마무리 되어서 return.
            return new TreeNode<TKey, TValue>(key, value);
        }
        int compare = key.CompareTo(node.Key);
        if (compare < 0)
        {
            node.Left = Add(node.Left, key, value);
        }
        else if (compare > 0)
        {
            node.Right = Add(node.Right, key, value);
        }
        else
        {
            throw new ArgumentException($"키 {node.Key} 가 존재합니다.");
        }

        UpdateHeight(node);
        return node;
    }


    // 얘는 위 놈과 다르게 중복된 값이면 exception이 아니라, 덮어씌움
    protected virtual TreeNode<TKey, TValue> AddOrUpdate(TreeNode<TKey, TValue> node, TKey key, TValue value)
    {
        if (node == null)
        {
            // root가 null인 상황에도, 마지막 자리 찾은 상황에도 얘로 마무리 되어서 return.
            return new TreeNode<TKey, TValue>(key, value);
        }
        int compare = key.CompareTo(node.Key);
        if (compare < 0)
        {
            node.Left = AddOrUpdate(node.Left, key, value);
        }
        else if (compare > 0)
        {
            node.Right = AddOrUpdate(node.Right, key, value);
        }
        else
        {
            node.Value = value;
        }

        UpdateHeight(node);
        return node;
    }
    
    public void Clear()
    {
        root = null;
    }

    public bool Contains(KeyValuePair<TKey, TValue> item)
    {
        return TryGetValue(item.Key, out _);
    }

    public bool ContainsKey(TKey key)
    {
        return TryGetValue(key, out _);
    }

    public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
    {
        foreach(var item in this)
        {
            array[arrayIndex++] = item;
        }
    }


    // foreach 문에서 쓸 iterator 함수
    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        return InOrderTraversal().GetEnumerator();
    }

    public virtual IEnumerable<KeyValuePair<TKey, TValue>> InOrderTraversal()
    {
        return InOrderTraversal(root);
    }

    protected virtual IEnumerable<KeyValuePair<TKey, TValue>> InOrderTraversal(TreeNode<TKey, TValue> node)
    {
        if(node != null)
        {
            foreach(var kvp in InOrderTraversal(node.Left))
            {
                yield return kvp;
            }
            yield return new KeyValuePair<TKey,  TValue>(node.Key, node.Value); // 가운데
            foreach(var kvp in InOrderTraversal(node.Right))
            {
                yield return kvp;
            }
        }
    }

    public virtual IEnumerable<KeyValuePair<TKey, TValue>> PreOrderTraversal()
    {
        return PreOrderTraversal(root);
    }

    protected virtual IEnumerable<KeyValuePair<TKey, TValue>> PreOrderTraversal(TreeNode<TKey, TValue> node)
    {
        if (node != null)
        {
            yield return new KeyValuePair<TKey, TValue>(node.Key, node.Value); // 가운데
            foreach (var kvp in PreOrderTraversal(node.Left))
            {
                yield return kvp;
            }
            foreach (var kvp in PreOrderTraversal(node.Right))
            {
                yield return kvp;
            }
        }
    }

    public virtual IEnumerable<KeyValuePair<TKey, TValue>> PostOrderTraversal()
    {
        return PostOrderTraversal(root);
    }

    protected virtual IEnumerable<KeyValuePair<TKey, TValue>> PostOrderTraversal(TreeNode<TKey, TValue> node)
    {
        if (node != null)
        {
            foreach (var kvp in PostOrderTraversal(node.Left))
            {
                yield return kvp;
            }
            foreach (var kvp in PostOrderTraversal(node.Right))
            {
                yield return kvp;
            }
            yield return new KeyValuePair<TKey, TValue>(node.Key, node.Value); // 가운데
        }
    }

    public virtual IEnumerable<KeyValuePair<TKey, TValue>> LevelOrderTraversal()
    {
        return LevelOrderTraversal(root);
    }

    protected virtual IEnumerable<KeyValuePair<TKey, TValue>> LevelOrderTraversal(TreeNode<TKey, TValue> node)
    {
        // iterator 함수는 yield break 만나면 종료여
        if (node == null) yield break;

        var queue = new Queue<TreeNode<TKey, TValue>>();
        queue.Enqueue(node);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            yield return new KeyValuePair<TKey, TValue>(current.Key, current.Value);

            if (current.Left != null)  queue.Enqueue(current.Left);
            if (current.Right != null) queue.Enqueue(current.Right);
        }
    }


    public bool Remove(TKey key)
    {
        // 지우는거 성공시 true, 실패하면 false
        int initialCount = Count;
        root = Remove(root, key);
        return Count < initialCount;
    }

    public bool Remove(KeyValuePair<TKey, TValue> item)
    {
        return Remove(item.Key);
    }

    protected virtual TreeNode<TKey, TValue> Remove(TreeNode<TKey, TValue> node, TKey key)
    {
        if(node == null)
        {
            return node;
        }

        int compare = key.CompareTo(node.Key);
        if ((compare < 0))
        {
            node.Left = Remove(node.Left, key);
        }
        else if(compare > 0)
        {
            node.Right = Remove(node.Right, key);
        }
        else
        {
            if(node.Left == null)
            {
                return node.Right;
            }
            else if(node.Right == null)
            {
                return node.Left;
            }

            TreeNode<TKey, TValue> minNode = FindMin(node.Right);

            node.Key = minNode.Key;
            node.Value = minNode.Value;

            node.Right = Remove(node.Right, minNode.Key);
        }

        UpdateHeight(node);
        return node;
    }

    protected virtual TreeNode<TKey, TValue> FindMin(TreeNode<TKey, TValue> node)
    {
        while(node.Left != null)
        {
            node = node.Left;
        }
        return node;
    }

    // 재귀 호출의 시작. 외부에선 얘에 접근하고, 아래 함수로 넘어가서 재귀적으로 계속 찾음.
    public bool TryGetValue(TKey key, out TValue value)
    {
        return TryGetValue(root, key, out value);
    }

    protected bool TryGetValue(TreeNode<TKey, TValue> node, TKey key, out TValue value)
    {
        if(node == null)
        {
            value = default;
            return false;
        }

        int compare = key.CompareTo(node.Key);
        if(compare == 0)
        {
            value = node.Value;
            return true;
        }
        else if(compare < 0) // 음수 -> 왼쪽 탐색
        {
            return TryGetValue(node.Left, key, out value);
        }
        else // 양수 -> 오른쪽 탐색
        {
            return TryGetValue(node.Right, key, out value);
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    protected virtual void UpdateHeight(TreeNode<TKey, TValue> node)
    {
        node.Height = Mathf.Max(Height(node.Left), Height(node.Right));
    }

    protected int Height(TreeNode<TKey, TValue> node)
    {
        return node == null ? 0 : node.Height;
    }
}
