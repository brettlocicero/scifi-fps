using UnityEngine;

public class RoomObject : MonoBehaviour
{
    public Transform[] sockets;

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