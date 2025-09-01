using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Steps : MonoBehaviour
{
    public TextMeshProUGUI text;      // drag a UI Text here
    public int steps;
    public int compares;
    public int swaps;

    public void Clear()
    {
        steps = 0; compares = 0; swaps = 0;
        Show();
    }

    public void AddStep()      { steps++; Show(); }
    public void AddCompare()   { steps++; compares++; Show(); }
    public void AddSwap()      { steps++; swaps++; Show(); }

    void Show()
    {
        if (text) text.text = "Steps: " + steps + "  Comp: " + compares + "  Swap: " + swaps;
    }
}
