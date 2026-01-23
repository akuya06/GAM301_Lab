using UnityEngine;
using UnityEngine.AI;

public class EnemyMove : MonoBehaviour
{
    private NavMeshAgent navMeshAgent;
    private Transform destinationPoint;
    private bool hasReachedDestination = false;
    public float stoppingDistance = 0.5f;
    
    // Health System
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    private HealthBar healthBar;

    void Start()
    {
        // Khởi tạo health
        currentHealth = maxHealth;
        
        // Lấy HealthBar component
        healthBar = GetComponent<HealthBar>();
        if (healthBar != null)
        {
            healthBar.Initialize(maxHealth);
        }
        
        // Lấy NavMeshAgent component
        navMeshAgent = GetComponent<NavMeshAgent>();
        
        if (navMeshAgent == null)
        {
            Debug.LogError("NavMeshAgent không được tìm thấy trên object này!");
            return;
        }

        // Tìm điểm đích (tag "Destination")
        destinationPoint = GameObject.FindGameObjectWithTag("Destination")?.transform;
        
        if (destinationPoint == null)
        {
            Debug.LogWarning("Không tìm thấy điểm đích! Vui lòng đặt một object với tag 'Destination'");
            return;
        }

        // Thiết lập điểm đích cho NavMeshAgent
        if (navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.SetDestination(destinationPoint.position);
        }
    }

    void Update()
    {
        if (destinationPoint == null || !navMeshAgent.isOnNavMesh)
            return;

        // Kiểm tra xem quái đã đến đích hay chưa
        if (!hasReachedDestination && 
            !navMeshAgent.hasPath || 
            navMeshAgent.remainingDistance <= stoppingDistance)
        {
            if (!navMeshAgent.hasPath || navMeshAgent.velocity.sqrMagnitude == 0f)
            {
                ReachDestination();
            }
        }
    }

    // Gọi khi quái đến đích
    private void ReachDestination()
    {
        hasReachedDestination = true;
        Debug.Log("Quái đã đến đích! Game Over!");
        
        // Gọi Game Over
        GameManager.Instance.GameOver();
    }

    // Reset khi quái bị tiêu diệt (nếu cần)
    public void ResetEnemy()
    {
        currentHealth = maxHealth;
        hasReachedDestination = false;
        if (healthBar != null)
        {
            healthBar.UpdateHealthBar(currentHealth, maxHealth);
        }
        if (navMeshAgent.isOnNavMesh && destinationPoint != null)
        {
            navMeshAgent.SetDestination(destinationPoint.position);
        }
    }
    
    // Hàm nhận damage
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log($"Quái nhận {damage} damage! HP: {currentHealth}/{maxHealth}");
        
        // Cập nhật health bar
        if (healthBar != null)
        {
            healthBar.UpdateHealthBar(currentHealth, maxHealth);
        }
        
        // Kiểm tra nếu quái chết
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    // Hàm chết
    private void Die()
    {
        Debug.Log("Quái đã chết!");
        
        // Gọi SpawnManager nếu tồn tại
        SpawnManager spawnManager = FindObjectOfType<SpawnManager>();
        if (spawnManager != null)
        {
            spawnManager.OnEnemyDestroyed();
        }
        
        // Xóa quái
        Destroy(gameObject);
    }
    
    // Hàm lấy health hiện tại
    public float GetCurrentHealth()
    {
        return currentHealth;
    }
    
    // Hàm lấy max health
    public float GetMaxHealth()
    {
        return maxHealth;
    }
}
