using System.Collections.Generic;
using UnityEngine;

public class BarSpawner : MonoBehaviour
{
    public GameObject barPrefab; // assign BarPrefab
    public Transform root;       // assign an empty GameObject

    public int count = 20;
    public int min = 1;
    public int max = 20;
    public float spacing = 1.1f;

    public List<Bar> bars = new List<Bar>();

    void OnValidate()
    {
        if (root == null) root = this.transform;
        if (min > max) { int t = min; min = max; max = t; }
        if (count < 1) count = 1;
    }

    public void ClearAll()
    {
        for (int i = root.childCount - 1; i >= 0; i--)
            Destroy(root.GetChild(i).gameObject);
        bars.Clear();
    }

    public void CreateRandom()
    {
        ClearAll();
        for (int i = 0; i < count; i++)
        {
            var go = Instantiate(barPrefab, root);
            go.name = "Bar_" + i;
            var t = go.transform;
            t.localPosition = new Vector3(i * spacing, 0, 0);
            var b = go.GetComponent<Bar>();
            int v = Random.Range(min, max + 1);
            b.SetHeight(v);
            b.SetNormal();
            bars.Add(b);
        }
    }

    public void CreateSorted()
    {
        ClearAll();
        int step = Mathf.Max(1, (max - min) / Mathf.Max(1, count - 1));
        int v = min;
        for (int i = 0; i < count; i++)
        {
            var go = Instantiate(barPrefab, root);
            go.name = "Bar_" + i;
            var t = go.transform;
            t.localPosition = new Vector3(i * spacing, 0, 0);
            var b = go.GetComponent<Bar>();
            b.SetHeight(v);
            b.SetNormal();
            bars.Add(b);
            v += step;
        }
    }

    public void ResetColors()
    {
        foreach (var b in bars) b.SetNormal();
    }

    public int[] GetValues()
    {
        int[] a = new int[bars.Count];
        for (int i = 0; i < a.Length; i++) a[i] = bars[i].value;
        return a;
    }
}
