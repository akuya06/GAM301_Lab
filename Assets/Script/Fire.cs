using UnityEngine;
using System.Collections;

public class Fire : MonoBehaviour
{
    public GameObject bulletPrefab; // Prefab của viên đạn
    public Transform muzzlePoint; // Vị trí nòng súng (transform child)
    public float bulletSpeed = 30f; // Tốc độ bắn
    public float trajectoryTime = 5f; // Thời gian hiển thị đường đạn (giây)
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(FireBulletsRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        // Vẽ đường đạn mỗi frame
        DrawTrajectory();
    }

    // Vẽ đường dự đoán của đạn
    void DrawTrajectory()
    {
        if (muzzlePoint == null)
            return;

        Vector3 shootPosition = muzzlePoint.position;
        Vector3 shootDirection = muzzlePoint.up;
        Vector3 currentPos = shootPosition;
        float gravity = Physics.gravity.y; // Gravity 3D
        float timeStep = 0.05f; // Bước thời gian nhỏ để vẽ mượt

        // Vẽ đường đạn qua nhiều điểm
        for (float t = 0; t < trajectoryTime; t += timeStep)
        {
            Vector3 nextPos = shootPosition + (shootDirection * bulletSpeed * t) + (Vector3.up * gravity * t * t * 0.5f);
            Debug.DrawLine(currentPos, nextPos, Color.red, 0.05f);
            currentPos = nextPos;
        }
    }

    // Coroutine bắn đạn mỗi 3 giây
    IEnumerator FireBulletsRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(3f);
            FireBullet();
        }
    }

    // Phương thức bắn đạn
    void FireBullet()
    {
        if (bulletPrefab == null)
        {
            Debug.LogWarning("Bullet Prefab chưa được gán!");
            return;
        }

        // Xác định vị trí bắn từ nòng súng
        Vector3 shootPosition = muzzlePoint != null ? muzzlePoint.position : transform.position;

        // Tạo viên đạn tại vị trí nòng súng
        GameObject bullet = Instantiate(bulletPrefab, shootPosition, Quaternion.identity);

        // Lấy hướng bắn từ hướng của nòng súng (transform.up để bắn chéo lên)
        Vector3 shootDirection = muzzlePoint != null ? muzzlePoint.up : transform.up;
        
        // Thêm velocity để viên đạn bay
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = shootDirection * bulletSpeed;
            rb.useGravity = true;
            // Gravity sẽ tự động kéo viên đạn xuống tạo cong rơi
        }

        
    }
}

