using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Speed : MonoBehaviour
{
    public Sort sort;      // drag your SortSystem here (optional)
    public Search search;  // drag your SearchSystem here (optional)
    public TextMeshProUGUI label;     // optional UI Text to show current delay
    public float min = 0f;   // fastest (no delay)
    public float max = 0.2f; // slowest

    public void Set(float t)
    {
        float d = Mathf.Lerp(max, min, Mathf.Clamp01(t)); // right = faster
        if (sort) sort.delay = d;
        if (search) search.delay = d;
        if (label) label.text = "Delay: " + Mathf.RoundToInt(d * 1000f) + " ms";
    }
}
