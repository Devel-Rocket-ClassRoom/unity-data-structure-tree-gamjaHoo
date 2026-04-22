using UnityEngine;

public class TreeTest : MonoBehaviour
{
    private void Start()
    {
        var bst = new BinarySearchTree<string, string>();
        bst["2"] = "DEF";
        bst["4"] = "MNO";
        bst["6"] = "STU";
        bst["1"] = "GHI";
        bst["3"] = "JKL";
        bst["5"] = "PQR";



        foreach (var pair in bst.InOrderTraversal())
        {
            Debug.Log(pair);
        }



        foreach(var pair in bst.LevelOrderTraversal())
        {
            Debug.Log(pair);
        }
    }
}
