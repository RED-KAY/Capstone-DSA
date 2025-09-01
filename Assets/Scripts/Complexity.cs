using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Complexity : MonoBehaviour
{
    public TextMeshProUGUI text; // drag a UI Text here

    public void Clear()
    {
        if (text) text.text = "";
    }

    public void Bubble()
    {
        Set("Bubble Sort",
            "Best: O(n)",
            "Average: O(n^2)",
            "Worst: O(n^2)",
            "Space: O(1)");
    }

    public void Insertion()
    {
        Set("Insertion Sort",
            "Best: O(n)",
            "Average: O(n^2)",
            "Worst: O(n^2)",
            "Space: O(1)");
    }

    public void Linear()
    {
        Set("Linear Search",
            "Best: O(1)",
            "Average: O(n)",
            "Worst: O(n)",
            "Space: O(1)");
    }

    public void Binary()
    {
        Set("Binary Search (sorted)",
            "Best: O(1)",
            "Average: O(log n)",
            "Worst: O(log n)",
            "Space: O(1)");
    }

    void Set(string title, string best, string avg, string worst, string space)
    {
        if (!text) return;
        text.text = title + "\n" + best + "\n" + avg + "\n" + worst + "\n" + space;
    }
}
