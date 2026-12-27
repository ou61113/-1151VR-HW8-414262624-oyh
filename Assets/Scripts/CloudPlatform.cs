using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(PlatformEffector2D))]
public sealed class CloudPlatform : MonoBehaviour
{
    public int index;
    public Transform drawing;
    Vector3 original;
    SpriteRenderer ink;
    public void SetOpacity(float alpha)
    {
        ink.color = new Color(1, 1, 1, alpha);
    }
    float landed = -1f;

    void Awake()
    {
        original = drawing.localScale;
        ink = drawing.GetComponent<SpriteRenderer>();
        GetComponent<BoxCollider2D>().usedByEffector = true;
        var platform = GetComponent<PlatformEffector2D>();
        platform.useOneWay = true;
        platform.surfaceArc = 150f;
    }

    public void Land() { landed = Time.time; }

    // 只有圖案回彈，站立平面保持不動。
    void Update()
    {
        float t = Mathf.Clamp01((Time.time - landed) / 0.32f);
        float squash = Mathf.Sin(t * Mathf.PI * 2f) * (1f - t);
        drawing.localScale = Vector3.Scale(original, new Vector3(1f + 0.055f * squash, 1f - 0.18f * squash, 1));
    }
}
