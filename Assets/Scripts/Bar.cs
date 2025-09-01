using UnityEngine;

public class Bar : MonoBehaviour
{
    public int value;
    public Transform body;   // child that actually scales (e.g., a Cube named "Body")
    public Renderer rend;

    public float width = 1f;
    public float depth = 1f;

    public Color normal = Color.white;
    public Color compare = Color.yellow;
    public Color swap = Color.red;
    public Color found = Color.green;

    void Awake()
    {
        if (body == null)
        {
            if (transform.childCount > 0) body = transform.GetChild(0);
            else body = transform;
        }
        if (rend == null)
        {
            rend = body.GetComponentInChildren<Renderer>();
            if (rend == null) rend = GetComponentInChildren<Renderer>();
        }
    }

    public void SetHeight(int v)
    {
        value = v;

        // keep parent anchored on ground (y = 0)
        var tp = transform.localPosition;
        tp.y = 0f;
        transform.localPosition = tp;

        // scale only the child "body", lift it so base touches ground
        if (body == null) body = transform;

        var s = body.localScale;
        s.x = width;
        s.z = depth;
        s.y = Mathf.Max(0.1f, v);
        body.localScale = s;

        var p = body.localPosition;
        p.x = 0f;
        p.z = 0f;
        p.y = s.y * 0.5f; // puts base at y = 0
        body.localPosition = p;
    }

    public void SetColor(Color c)
    {
        if (rend != null) rend.material.color = c;
    }

    public void SetNormal()  { SetColor(normal); }
    public void SetCompare() { SetColor(compare); }
    public void SetSwap()    { SetColor(swap); }
    public void SetFound()   { SetColor(found); }
}