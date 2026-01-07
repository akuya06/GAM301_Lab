using UnityEngine;
using System.Collections;

public class SpawnRandomPositionInAnArea: MonoBehaviour
{
    public GameObject objectToSpawn;
    public Vector3 areaSize = new Vector3(10f, 10f, 10f);
    public float spawnInterval = 2f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            SpawnObject();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnObject()
    {
        Vector3 randomOffset = new Vector3(
            Random.Range(-areaSize.x / 2, areaSize.x / 2),
            Random.Range(-areaSize.y / 2, areaSize.y / 2),
            Random.Range(-areaSize.z / 2, areaSize.z / 2)
        );

        Vector3 randomPosition = transform.position + randomOffset;

        Instantiate(objectToSpawn, randomPosition, Quaternion.identity);
        // Debug.Log("Spawned object at: " + randomPosition);
    }

    void OnDrawGizmosSelected()
    {
        // Vẽ hình khối 3D để hiển thị area size
        Gizmos.color = Color.green;
        Vector3 center = transform.position;
        Gizmos.DrawWireCube(center, areaSize);
    }
}