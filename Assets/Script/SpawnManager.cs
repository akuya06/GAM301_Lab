using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private int maxEnemies = 5;
    
    private float spawnTimer = 0f;
    private int enemyCount = 0;

    void Start()
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("Enemy Prefab không được gán!");
            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogWarning("Spawn Point không được gán! Sử dụng vị trí hiện tại của SpawnManager");
            spawnPoint = transform;
        }
    }

    void Update()
    {
        // Không spawn nếu game over
        if (GameManager.Instance.IsGameOver())
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval && enemyCount < maxEnemies)
        {
            SpawnEnemy();
            spawnTimer = 0f;
        }
    }

    private void SpawnEnemy()
    {
        GameObject newEnemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
        
        // Thêm EnemyMove script nếu chưa có
        if (newEnemy.GetComponent<EnemyMove>() == null)
        {
            newEnemy.AddComponent<EnemyMove>();
        }

        enemyCount++;
        Debug.Log($"Quái được spawn! Tổng: {enemyCount}/{maxEnemies}");
    }

    // Gọi khi quái bị tiêu diệt
    public void OnEnemyDestroyed()
    {
        enemyCount--;
        Debug.Log($"Quái bị tiêu diệt! Còn lại: {enemyCount}/{maxEnemies}");
    }

    public int GetEnemyCount()
    {
        return enemyCount;
    }
}
