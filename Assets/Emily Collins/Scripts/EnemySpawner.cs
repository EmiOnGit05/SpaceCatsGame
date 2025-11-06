using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnIntervalMin = 1f;
    public float spawnIntervalMax = 3f;

    private float nextSpawnTime;
    private Camera cam;
    private float screenLeft;
    private float screenRight;
    private float screenTop;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.cam = Camera.main;

        Vector3 bottomLeft = this.cam.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 topRight = this.cam.ViewportToWorldPoint(new Vector3(1, 1, 0));

        this.screenLeft = bottomLeft.x;
        this.screenRight = topRight.x;
        this.screenTop = topRight.y;

        this.ScheduleNextSpawn();
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time >= this.nextSpawnTime)
        {
            this.SpawnEnemy();
            this.ScheduleNextSpawn();
        }
    }

    void ScheduleNextSpawn() {
        this.nextSpawnTime = Time.time + Random.Range(spawnIntervalMin, spawnIntervalMax);
    }

    void SpawnEnemy()
    {
        float randomX = Random.Range(screenLeft, screenRight);
        Vector3 spawnPos = new Vector3(randomX, screenTop + 1f, 0);
        Instantiate(this.enemyPrefab, spawnPos, Quaternion.identity);
    }
}
