// PlayerController.cs
using UnityEngine;

// Attach to Player GameObject. Requires Rigidbody2D and Collider2D.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour {
    Rigidbody2D rb;
    public float speed = GameConstants.PLAYER_SPEED;
    public float jumpForce = GameConstants.PLAYER_JUMP_FORCE;

    public Transform projectileSpawn;
    public GameObject projectilePrefab;

    bool isGrounded = true; // simple ground check — replace with better detector in production

    void Awake() {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update() {
        if (GameManager.Instance.State != GameState.Playing) return;

        HandleMovement();
        HandleActions();
    }

    void HandleMovement() {
        float hx = Input.GetAxisRaw("Horizontal"); // -1/0/1
        Vector2 vel = rb.linearVelocity;
        vel.x = hx * speed;
        rb.linearVelocity = vel;

        if (Input.GetButtonDown("Jump") && isGrounded) {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }
    }

    void HandleActions() {
        if (Input.GetButtonDown("Fire1") && projectilePrefab != null && projectileSpawn != null) {
            SpawnProjectile(transform.localScale.x >= 0 ? Vector2.right : Vector2.left);
        }
    }

    void SpawnProjectile(Vector2 dir) {
        GameObject p = Instantiate(projectilePrefab, projectileSpawn.position, Quaternion.identity);
        var proj = p.GetComponent<Projectile>();
        if (proj != null) proj.Initialize(dir.normalized * GameConstants.PROJECTILE_SPEED);
    }

    void OnCollisionEnter2D(Collision2D col) {
        // naive ground detection
        if (col.contacts.Length > 0) {
            foreach (var c in col.contacts) {
                if (Vector2.Dot(c.normal, Vector2.up) > 0.5f) {
                    isGrounded = true;
                    break;
                }
            }
        }
    }
}
