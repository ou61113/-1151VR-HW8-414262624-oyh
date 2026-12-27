using UnityEngine;

[RequireComponent(typeof(Camera))]
public sealed class CameraFollow : MonoBehaviour
{
    public PlayerController player;
    public SpriteRenderer sky, title, hint, counter;
    public Sprite[] numbers;
    Camera lens;
    CloudPlatform[] platforms;
    void Awake()
    {
        lens = GetComponent<Camera>();
        if (player) platforms = FindObjectsByType<CloudPlatform>(FindObjectsSortMode.None);
    }

    void LateUpdate()
    {
        float h = Mathf.Max(9.6f, 8.1f / lens.aspect);
        float w = h * lens.aspect;
        lens.orthographicSize = h * 0.5f;
        var bounds = sky.sprite.bounds.size;
        float scale = Mathf.Max(w / bounds.x, h / bounds.y) * 1.002f;
        sky.transform.localScale = new Vector3(scale,scale,1);
        if (!player) return; // ClearScene 只需要調整背景大小。
        float feet = player.transform.position.y - PlayerController.Feet;
        transform.position = new Vector3(0, Mathf.Max(0,feet) + 2.30f, -10);
        // 視窗很窄時，讓遠處雲朵在標題下方逐漸出現。
        foreach (var platform in platforms)
        {
            float belowTop = transform.position.y + h/2 - platform.transform.position.y;
            platform.SetOpacity(w < 14 ? Mathf.Clamp01((belowTop - 1.56f) / 0.58f) : 1f);
        }
        title.transform.localPosition = new Vector3(-w/2 + 1.84f, h/2 - 0.94f, 10);
        counter.transform.localPosition = new Vector3(w/2 - 1.37f, h/2 - 0.84f, 10);
        counter.sprite = numbers[Mathf.Min(player.Highest,numbers.Length-1)];
        hint.enabled = !player.Started;
        hint.transform.localPosition = new Vector3(0, -h/2 + 0.69f, 10);
    }
}
