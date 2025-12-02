using UnityEngine;

// Base bullet that moves in a direction and checks parry
public class BulletBase : MonoBehaviour
{
    public float speed = 5f;
    public ParryDir direction;
    private Vector2 dirVec;

    private PlayerParry player;

    void Awake()
    {
        player = FindObjectOfType<PlayerParry>();
        dirVec = ConvertDir(direction); // convert enum to vector
    }

    public void SetDirection(ParryDir d)
    {
        direction = d;
        dirVec = ConvertDir(direction);
    }
    void Update()
    {
        transform.Translate(dirVec * speed * Time.deltaTime);
    }

    Vector2 ConvertDir(ParryDir d)
    {
        switch (d)
        {
            case ParryDir.Left: return Vector2.left;
            case ParryDir.Right: return Vector2.right;
            case ParryDir.Up: return Vector2.down;
            case ParryDir.DiagLeft: return new Vector2(1, 1).normalized;
            case ParryDir.DiagRight: return new Vector2(-1, 1).normalized;
        }
        return Vector2.zero;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Shield"))
        {
            PlayerParry p = col.GetComponentInParent<PlayerParry>();
            if (p != null)
            {
                if (p.TryParry(direction))
                    Destroy(gameObject);
            }
            return;
        }

        if (col.CompareTag("Player"))
        {
            Debug.Log("Hit Player!");
            Destroy(gameObject);
        }
        Destroy(gameObject);
    }

}
