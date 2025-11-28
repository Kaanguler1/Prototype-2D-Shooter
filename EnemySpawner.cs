using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance { get; private set; }

    private float timer;
    private float spawnTime = 15f;
    private int minSpawnCount = 20;
    private int maxSpawnCount = 11;
    private float minSpawnRadius = 10f;
    private float maxSpawnRadius = 15f;
    [SerializeField] private GameObject enemy;

    [Header("Wave Variables")]
    private int waveCountLevel = 1;
    private float waveCountMultiplier = 0.2f;
    private float damageMultiplier = 0.05f;
    private float healthMultiplier = 0.1f;
    private float speedMultiplier = 0.05f;
    

    private void Awake()
    {
        Instance = this;
    }
    private void Update()
    {
        SpawnEnemyAlways();
    }
    public void SetEnemyStats(float enemyHealth,float enemyDamage,float enemySpeed)
    {
        enemyHealth = enemyHealth + ( enemyHealth * ((waveCountLevel -1) * healthMultiplier));
        enemyDamage = enemyDamage + (waveCountLevel * damageMultiplier);
        enemySpeed = enemySpeed + (waveCountLevel * speedMultiplier);
        Debug.Log($"  düþman caný : {enemyHealth} , düþmanHasarý {enemyDamage}, düþman Hýzý {enemySpeed} ");
    }
    private void SetEnemyPosition()
    {
        int randomInt = Mathf.RoundToInt(minSpawnCount +( waveCountLevel * waveCountMultiplier));
        for (int i = 0; i < randomInt; i++)
        {
            Vector3 randomPos = GetRandomPosition();
            Instantiate(enemy, randomPos, Quaternion.identity);

        }
        waveCountLevel++;
        Debug.Log(randomInt);
        /*for (int i = 0; i < spawnCount; i++)
        {
            float angle = i * Mathf.PI * 2 / spawnCount;
            float x = spawnRadius * Mathf.Cos(angle);
            float y = spawnRadius * Mathf.Sin(angle);
            Vector3 targetPos = new Vector3(x + Player.Instance.transform.position.x, y + Player.Instance.transform.position.y, 0);
            GameObject en = Instantiate(enemy, targetPos, Quaternion.identity);
        }*/
    }
    private Vector3 GetRandomPosition()
    {
        Vector2 random = Random.insideUnitSphere;
        random = random.normalized;
        float randomDistance = Random.Range(minSpawnRadius, maxSpawnRadius);
        Vector3 playerPos = Player.Instance.transform.position;
        Vector3 randomPos = playerPos + (Vector3)(random * randomDistance);

        return randomPos;
    }
    private void SpawnEnemyAlways()
    {
        timer += Time.deltaTime;
        if(timer >= spawnTime)
        {
            SetEnemyPosition();
            
            timer = 0;
        }
    }
}
