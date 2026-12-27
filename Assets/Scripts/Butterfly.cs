using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public sealed class Butterfly : MonoBehaviour
{
    public PlayerController player;
    public CloudPlatform[] route;
    public Transform wings;
    public bool Ready { get; private set; }
    Rigidbody2D body;
    BoxCollider2D goal;
    Vector3 size;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        goal = GetComponent<BoxCollider2D>();
        goal.enabled = false;
        size = wings.localScale;
    }

    void FixedUpdate()
    {
        int last = route.Length - 1;
        int target = Mathf.Min(player.Highest + 2, last);
        float t = Time.fixedTime;
        Vector2 anchor = route[target].transform.position;
        Vector2 destination = anchor + new Vector2(0.32f * Mathf.Sin(2.1f*t), 1.14f + 0.13f * Mathf.Sin(3.4f*t));
        body.MovePosition(Vector2.MoveTowards(body.position, destination, 6.5f * Time.fixedDeltaTime));

        // 只有真正到達頂端的蝴蝶才是終點。
        if (!Ready && target == last && Vector2.Distance(body.position, destination) < 0.18f)
        {
            Ready = true;
            goal.enabled = true;
        }
    }

    void Update()
    {
        wings.localScale = Vector3.Scale(size, new Vector3(0.78f + 0.22f * Mathf.Cos(Time.time * 14f), 1, 1));
        wings.localRotation = Quaternion.Euler(0, 0, 10f * Mathf.Sin(Time.time * 2.6f));
    }
}
