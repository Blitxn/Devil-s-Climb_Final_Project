using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [Header("State names in your Animator")]
    public string idle = "Idle";
    public string run = "Run";
    public string jump = "jump";
    public string fall = "Fall";
    public string ladder = "Ladder";

    Animator anim;
    Rigidbody2D rb;
    PlayerController pc;
    string current;

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        pc = GetComponent<PlayerController>();
    }

    void Update()
    {
        float vx = Mathf.Abs(rb.linearVelocity.x);
        float vy = rb.linearVelocity.y;

        string next;
        anim.speed = 1f;

        if (pc.IsClimbing)
        {
            next = ladder;
            // Freeze the animation when not moving on the ladder
            if (Mathf.Abs(vy) < 0.1f) anim.speed = 0f;
        }
        else if (vy > 0.1f) next = jump;
        else if (vy < -0.1f) next = fall;
        else if (vx > 0.1f) next = run;
        else next = idle;

        if (next != current)
        {
            anim.Play(next);
            current = next;
        }
    }
}
