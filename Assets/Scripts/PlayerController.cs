using UnityEngine;
using UnityEngine.SceneManagement;

// 主角的位置是身體中心，腳底比中心低 0.6 單位。
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(Animator))]
public sealed class PlayerController : MonoBehaviour
{
    public float speed = 5.8f;
    public float jumpImpulse = 13.1f;
    public CloudPlatform startCloud;
    public int Highest { get; private set; }
    public bool Started { get; private set; }
    public const float Feet = 0.6f;

    Rigidbody2D body;
    Animator animator;
    CloudPlatform checkpoint;
    float axis, lastFloorTime = -1f, jumpUntil = -1f;
    string pose;
    bool leaving;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        animator = GetComponent<Animator>();
        checkpoint = startCloud;
    }

    void Update()
    {
        if (leaving) return;
        if (GameKeys.Restart)
        {
            leaving = true;
            SceneManager.LoadScene("GameScene");
            return;
        }

        axis = GameKeys.Horizontal;
        if (axis != 0f)
            transform.localScale = new Vector3(axis > 0 ? 1 : -1, 1, 1);

        // 提前一點按下空白鍵也能在落地時跳起。
        if (GameKeys.Jump) jumpUntil = Time.time + 0.13f;
        bool onFloor = Time.time - lastFloorTime <= 0.055f && body.linearVelocity.y <= 0.1f;
        string next = !onFloor ? "Air" : axis != 0 ? "Walk" : "Idle";
        if (pose != next)
        {
            pose = next;
            animator.Play("Base Layer." + next, 0, 0f);
        }
    }

    void FixedUpdate()
    {
        if (leaving) return;
        if (body.position.y - Feet < Mathf.Max(-1.85f, checkpoint.transform.position.y - 3.5f))
        {
            body.position = (Vector2)checkpoint.transform.position + Vector2.up * (Feet + 0.06f);
            body.linearVelocity = Vector2.zero;
            lastFloorTime = jumpUntil = -1f;
            return;
        }

        // 只控制水平速度，垂直加速度交給 Rigidbody2D。
        body.linearVelocity = new Vector2(axis * speed, body.linearVelocity.y);
        if (Time.time <= jumpUntil && Time.time - lastFloorTime <= 0.10f)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, 0);
            body.AddForce(Vector2.up * jumpImpulse, ForceMode2D.Impulse);
            lastFloorTime = jumpUntil = -1f;
            Started = true;
        }
    }

    void OnCollisionEnter2D(Collision2D hit) { CheckFloor(hit); }
    void OnCollisionStay2D(Collision2D hit) { CheckFloor(hit); }

    void CheckFloor(Collision2D hit)
    {
        if (body.linearVelocity.y > 0.1f || !hit.collider.TryGetComponent(out CloudPlatform cloud)) return;
        for (int i = 0; i < hit.contactCount; i++)
        {
            if (hit.GetContact(i).normal.y < 0.70f) continue;
            if (Time.time - lastFloorTime > 0.10f) cloud.Land();
            lastFloorTime = Time.time;
            if (cloud.index > Highest)
            {
                Highest = cloud.index;
                checkpoint = cloud;
            }
            break;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (leaving || !other.TryGetComponent(out Butterfly butterfly) || !butterfly.Ready) return;
        leaving = true;
        SceneManager.LoadScene("ClearScene");
    }
}
