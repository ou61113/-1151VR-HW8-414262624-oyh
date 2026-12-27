using UnityEngine;

// 羽翼後的金色軌跡與天空微光，重複利用同一組物件。
public sealed class SkyDust : MonoBehaviour
{
    public Sprite sparkle;
    public Transform butterfly;
    readonly SpriteRenderer[] dust = new SpriteRenderer[26];
    readonly Vector3[] history = new Vector3[10];
    float next;
    void Start()
    {
        for (int i=0; i<dust.Length; i++)
        {
            var s = new GameObject("Glimmer").AddComponent<SpriteRenderer>();
            s.transform.SetParent(transform, false);
            s.sprite = sparkle;
            s.sortingOrder = i < 16 ? -5 : 3;
            dust[i] = s;
        }
        for (int i=0; i<history.Length; i++) history[i] = butterfly.position;
    }

    void LateUpdate()
    {
        if (Time.time >= next)
        {
            next = Time.time + 0.066f;
            for (int i=history.Length-1; i>0; i--) history[i] = history[i-1];
            history[0] = butterfly.position;
        }
        for (int i=0; i<dust.Length; i++)
        {
            float t = Time.time;
            float size;
            if (i < 16)
            {
                float x = (i%2 == 0 ? -1 : 1) * (3.2f + (i * 1.74f) % 4.6f);
                float y = Mathf.Repeat(3.83f*i - transform.position.y*0.38f + t*0.08f,10f)-5;
                dust[i].transform.localPosition = new Vector3(x + 0.12f*Mathf.Sin(t + i),y,10);
                size = 0.12f + 0.075f * Mathf.Sin(i * 4 + 2.7f*t);
            }
            else
            {
                int j = i - 16;
                dust[i].transform.position = history[j] + Vector3.down * (0.23f + 0.052f*j);
                size = 0.124f - j*0.011f;
            }
            dust[i].transform.localScale = Vector3.one * (size / sparkle.bounds.size.x);
        }
    }
}
