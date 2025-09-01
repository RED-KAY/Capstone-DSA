using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Search : MonoBehaviour
{
    public BarSpawner spawner; // assign in Inspector
    public float delay = 0.05f;
    public TextMeshProUGUI targetText;    // optional UI text

    int target;
    bool running;
    public Steps steps;
    public Complexity info;

    public void PickTargetRandom()
    {
        if (spawner.bars.Count == 0) return;
        int i = Random.Range(0, spawner.bars.Count);
        target = spawner.bars[i].value;
        if (targetText) targetText.text = "Target: " + target;
        spawner.ResetColors();
    }

    public void Linear()
    {
        if (info) info.Linear();
        if (!running) StartCoroutine(LinearCo());
    }

    IEnumerator LinearCo()
    {
        running = true;
        if (steps) steps.Clear();
        foreach (var b in spawner.bars)
        {
            b.SetCompare();
            if (steps) steps.AddCompare();
            yield return new WaitForSeconds(delay);
            if (b.value == target)
            {
                b.SetFound();
                break;
            }
            b.SetNormal();
        }
        running = false;
    }

    public void Binary()
    {
        if (info) info.Binary();
        if (!running) StartCoroutine(BinaryCo());
    }

    IEnumerator BinaryCo()
    {
        running = true;
        if (steps) steps.Clear();
        int lo = 0, hi = spawner.bars.Count - 1;
        while (lo <= hi)
        {
            int mid = (lo + hi) / 2;
            var bm = spawner.bars[mid];
            bm.SetCompare();
            if (steps) steps.AddCompare();
            yield return new WaitForSeconds(delay);

            if (bm.value == target)
            {
                bm.SetFound();
                break;
            }
            bm.SetNormal();

            if (bm.value < target) lo = mid + 1; else hi = mid - 1;
            yield return new WaitForSeconds(delay);
        }
        running = false;
    }
    
    public void OnChangeScene(int sceneIndex)
    {
        EventManager.TriggerEvent<int>(Events.Game.k_OnChangeScene, sceneIndex);
    }
}
