using UnityEngine;

public class Dart : MonoBehaviour
{
    public int damage = 1;
    public float speed = 6f;
    public float lifetime = 4f;

    public void SetDirection(Vector2 dir)
    {
        dir = dir.normalized;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = dir * speed;

        // Flip the sprite if it flies left
        if (dir.x < 0f)
        {
            Vector3 s = transform.localScale;
            s.x = -Mathf.Abs(s.x);
            transform.localScale = s;
        }

        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // Ignore triggers (ladders, coins) and the dart wall itself
        if (other.isTrigger) return;
        if (other.GetComponentInParent<DartWall>() != null) return;

        Destroy(gameObject);   // hit a wall or floor
    }
}