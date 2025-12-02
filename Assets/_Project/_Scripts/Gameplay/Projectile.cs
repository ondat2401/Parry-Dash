// Projectile.cs
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Projectile : MonoBehaviour {
    Rigidbody2D rb;
    public float lifetime = GameConstants.PROJECTILE_LIFETIME;
    float timer = 0f;
    public int damage = 1;
    public LayerMask hitMask;

    void Awake() {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update() {
        timer += Time.deltaTime;
        if (timer >= lifetime) Destroy(gameObject);
    }

    public void Initialize(Vector2 velocity) {
        timer = 0f;
        rb.linearVelocity = velocity;
    }

    void OnTriggerEnter2D(Collider2D other) {
        // simple collision handling
        if (((1 << other.gameObject.layer) & hitMask) != 0) {
            // try to damage target if it has IDamageable
            var d = other.GetComponent<IDamageable>();
            if (d != null) d.ApplyDamage(damage);
            // spawn hit FX if needed
            Destroy(gameObject);
        }
    }
}

// small interface used for targets
public interface IDamageable {
    void ApplyDamage(int amount);
}
