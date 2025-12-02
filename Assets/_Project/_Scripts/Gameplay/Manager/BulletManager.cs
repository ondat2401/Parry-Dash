using UnityEngine;

// Manager spawn bullet in 5 random directions
public class BulletManager : MonoBehaviour
{
    public BulletBase bulletPrefab;
    public float minTime = 0.2f;
    public float maxTime = 1.5f;

    private float nextSpawnTime = 0f;
    public ParryDir parryDir;

    void Start()
    {
        ScheduleNextSpawn();
    }

    void Update()
    {
        nextSpawnTime -= Time.deltaTime;
        if (nextSpawnTime <= 0f)
        {
            SpawnRandomBullet();
            ScheduleNextSpawn();
        }
    }

    void ScheduleNextSpawn()
    {
        nextSpawnTime = Random.Range(minTime, maxTime);
    }

    void SpawnRandomBullet()
    {
        // Random 5 directions
        BulletBase b = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        b.SetDirection(parryDir);
    }
}
