using UnityEngine;

public class RoomObject : MonoBehaviour
{
    public Transform[] sockets;
    [SerializeField] Transform[] enemySpawns;
    [SerializeField] GameObject[] enemyPrefabs;

    bool triggered;

    void OnTriggerEnter(Collider other)
    {
        if (!triggered && other.CompareTag("Player"))
        {
            SpawnEnemies();
            triggered = true;
        }
    }

    void SpawnEnemies()
    {
        foreach (Transform point in enemySpawns)
        {
            GameObject enemy = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
            Instantiate(enemy, point.position, point.rotation, transform.parent);
        }
    }

    public Bounds GetBounds()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        Bounds bounds = renderers[0].bounds;

        foreach (Renderer r in renderers)
        {
            bounds.Encapsulate(r.bounds);
        }

        return bounds;
    }

    void OnDrawGizmosSelected()
    {
        foreach (Transform socket in sockets)
        {
            Gizmos.DrawRay(socket.position, socket.forward * 4f);
        }
    }
}