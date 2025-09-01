using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class QueueDemo : MonoBehaviour
{
    public GameObject nodePrefab; // assign NodePrefab
    public Transform root;        // assign empty Transform
    public float spacing = 1f;
    public int startCount = 0;

    public Color front = Color.cyan;   // dequeue side (index 0)
    public Color back = Color.gray;    // newest at the back
    public Color frontFlash = new Color(1f, 0.6f, 0f); // quick orange flash
    public float flashTime = 0.15f;

    Queue<int> data = new Queue<int>();
    List<GameObject> nodes = new List<GameObject>();
    int nextVal = 1;

    void Start()
    {
        for (int i = 0; i < startCount; i++) Enqueue();
    }

    public void Enqueue()
    {
        data.Enqueue(nextVal++);
        var go = Instantiate(nodePrefab, root);
        go.name = "Node_" + nodes.Count;
        go.transform.localPosition = new Vector3(nodes.Count * spacing, 0, 0);
        nodes.Add(go);
        UpdateColors();
    }

    public void Dequeue()
    {
        if (data.Count == 0) return;
        StartCoroutine(DequeueCo());
    }

    IEnumerator DequeueCo()
    {
        // flash the FRONT node to signal dequeue
        var first = nodes[0];
        SetNodeColor(first, frontFlash);
        yield return new WaitForSeconds(flashTime);

        data.Dequeue();
        nodes.RemoveAt(0);
        Destroy(first);

        // reflow positions
        for (int i = 0; i < nodes.Count; i++)
            nodes[i].transform.localPosition = new Vector3(i * spacing, 0, 0);

        UpdateColors();
    }

    void UpdateColors()
    {
        int n = nodes.Count;
        if (n == 0) return;
        int denom = Mathf.Max(1, n - 1); // avoid /0
        // i = 0 is FRONT, i = n-1 is BACK
        for (int i = 0; i < n; i++)
        {
            float t = 1f - (float)i / denom; // 1 at front, 0 at back
            Color c = Color.Lerp(back, front, t);
            if (i == 0) c = front;           // keep front extra clear
            SetNodeColor(nodes[i], c);
        }
    }

    void SetNodeColor(GameObject go, Color c)
    {
        var r = go.GetComponentInChildren<Renderer>();
        if (r) r.material.color = c;
    }
}
