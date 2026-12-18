using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RoomObject : MonoBehaviour
{
    [SerializeField] GameObject[] enemyPrefabs;
    [SerializeField] Vector2Int enemyCount = new(2, 5);

    bool triggered;

    public Transform[] sockets => FindChildren("socket");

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
        List<Transform> points = new(FindChildren("spawn"));
        int count = Mathf.Min(Random.Range(enemyCount.x, enemyCount.y + 1), points.Count);

        for (int i = 0; i < count; i++)
        {
            Transform point = points[Random.Range(0, points.Count)];
            points.Remove(point);

            GameObject enemy = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
            Instantiate(enemy, point.position, point.rotation, transform.parent);
        }
    }

    Transform[] FindChildren(string key)
    {
        return GetComponentsInChildren<Transform>()
            .Where(t => t != transform && t.name.Contains(key, System.StringComparison.OrdinalIgnoreCase))
            .ToArray();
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