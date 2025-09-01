using System.Collections.Generic;
using UnityEngine;

public class StackDemo : MonoBehaviour
{
    public GameObject nodePrefab; // assign NodePrefab
    public Transform root;        // assign empty Transform
    public float spacing = 1f;
    public int startCount = 0;

    public Color top = Color.green;
    public Color bottom = Color.gray;

    Stack<int> data = new Stack<int>();
    List<GameObject> nodes = new List<GameObject>();
    int nextVal = 1;

    void Start()
    {
        for (int i = 0; i < startCount; i++) Push();
    }

    public void Push()
    {
        data.Push(nextVal++);
        var go = Instantiate(nodePrefab, root);
        go.name = "Node_" + nodes.Count;
        var t = go.transform;
        t.localPosition = new Vector3(0, nodes.Count * spacing, 0);
        nodes.Add(go);
        UpdateColors();
    }

    public void Pop()
    {
        if (data.Count == 0) return;
        data.Pop();
        var last = nodes[nodes.Count - 1];
        nodes.RemoveAt(nodes.Count - 1);
        Destroy(last);
        UpdateColors();
    }

    void UpdateColors()
    {
        int n = nodes.Count;
        if (n == 0) return;
        int denom = Mathf.Max(1, n - 1);
        // i = 0 is bottom, i = n-1 is top
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / denom;          // 0..1 bottom->top
            float u = 1f - t;                    // 1 at top
            SetNodeColor(nodes[i], Color.Lerp(bottom, top, u));
        }
    }

    void SetNodeColor(GameObject go, Color c)
    {
        var r = go.GetComponentInChildren<Renderer>();
        if (r) r.material.color = c; // per-instance color
    }


    public void OnChangeScene(int sceneIndex)
    {
        EventManager.TriggerEvent<int>(Events.Game.k_OnChangeScene, sceneIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

}
