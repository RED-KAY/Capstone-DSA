using System.Collections;
using UnityEngine;

public class Sort : MonoBehaviour
{
    public BarSpawner spawner; // assign in Inspector
    public float delay = 0.05f;
    bool running;
    public Steps steps;

    public Complexity info;

    public void Bubble()
    {
        if (info) info.Bubble();
        if (!running) StartCoroutine(BubbleCo());
    }

    IEnumerator BubbleCo()
    {
        running = true;
        if (steps) steps.Clear();
        var list = spawner.bars;
        int n = list.Count;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                Bar a = list[j];
                Bar b = list[j + 1];
                a.SetCompare();
                b.SetCompare();
                if (steps) steps.AddCompare();
                yield return new WaitForSeconds(delay);

                if (a.value > b.value)
                {
                    a.SetSwap(); b.SetSwap();
                    if (steps) steps.AddSwap();
                    yield return new WaitForSeconds(delay);

                    // swap in list
                    list[j] = b; list[j + 1] = a;

                    // swap positions
                    Vector3 pa = a.transform.localPosition;
                    a.transform.localPosition = b.transform.localPosition;
                    b.transform.localPosition = pa;
                }
                a.SetNormal(); b.SetNormal();
            }
            list[n - i - 1].SetFound();
        }
        list[0].SetFound();
        running = false;
    }

    public void Insertion()
    {
        if (info) info.Insertion();
        if (!running) StartCoroutine(InsertionCo());
    }

    IEnumerator InsertionCo()
    {
        running = true;
        if (steps) steps.Clear();
        var list = spawner.bars;
        int n = list.Count;

        for (int i = 1; i < n; i++)
        {
            int j = i;
            while (j > 0 && list[j - 1].value > list[j].value)
            {
                if (steps) steps.AddCompare();
                Bar left = list[j - 1];
                Bar right = list[j];
                left.SetSwap(); right.SetSwap();
                if (steps) steps.AddSwap();
                yield return new WaitForSeconds(delay);

                // swap in list
                list[j - 1] = right; list[j] = left;

                // swap positions
                Vector3 pL = left.transform.localPosition;
                left.transform.localPosition = right.transform.localPosition;
                right.transform.localPosition = pL;
                left.SetNormal(); right.SetNormal();
                j--;
                yield return new WaitForSeconds(delay);
            }
            list[i].SetCompare();

            yield return new WaitForSeconds(delay);
            list[i].SetNormal();
        }
        foreach (var b in list) b.SetFound();
        running = false;
    }

    public void OnChangeScene(int sceneIndex)
    {
        EventManager.TriggerEvent<int>(Events.Game.k_OnChangeScene, sceneIndex);
    }
}
