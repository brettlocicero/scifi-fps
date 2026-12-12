using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RegionSO", menuName = "Scriptable Objects/RegionSO")]
public class RegionSO : ScriptableObject
{
    public string regionName = "Unnamed Region";

    [Header("")]
    public RoomObject[] rooms;
    public RoomObject hallway;

    [Header("Settings")]
    public int roomCount = 10;
    public Vector2 hallwayLength = new(16f, 48f);
    [Range(0f, 1f)] public float directChance = 0.25f;

    public GameObject GenerateRegionFloor(int floorLevel)
    {
        Transform floor = new GameObject($"Floor {floorLevel}").transform;
        List<Transform> openSockets = new();
        List<Bounds> placed = new();

        RoomObject first = Instantiate(rooms[Random.Range(0, rooms.Length)], floor);
        openSockets.AddRange(first.sockets);
        placed.Add(first.GetBounds());

        int roomsPlaced = 1;
        int attempts = roomCount * 20;

        while (roomsPlaced < roomCount && openSockets.Count > 0 && attempts-- > 0)
        {
            if (TryConnect(floor, openSockets, placed))
            {
                roomsPlaced++;
            }
        }

        return floor.gameObject;
    }

    bool TryConnect(Transform floor, List<Transform> openSockets, List<Bounds> placed)
    {
        Transform socket = openSockets[Random.Range(0, openSockets.Count)];
        RoomObject hall = Random.value < directChance ? null : Instantiate(hallway, floor);
        RoomObject room = Instantiate(rooms[Random.Range(0, rooms.Length)], floor);
        Transform entry = room.sockets[Random.Range(0, room.sockets.Length)];
        Transform end = socket;

        if (hall)
        {
            Stretch(hall, Random.Range(hallwayLength.x, hallwayLength.y));
            Align(hall, hall.sockets[0], socket);
            end = hall.sockets[1];
        }

        Align(room, entry, end);

        // A dead end is only allowed while other sockets are still open, so the floor can't stall
        bool fits = openSockets.Count + room.sockets.Length > 2 && (!hall || Fits(hall, placed)) && Fits(room, placed);

        if (fits)
        {
            openSockets.Remove(socket);
            openSockets.AddRange(room.sockets);
            openSockets.Remove(entry);
            placed.Add(room.GetBounds());

            if (hall) placed.Add(hall.GetBounds());
        }

        else
        {
            Destroy(room.gameObject);

            if (hall) Destroy(hall.gameObject);
        }

        return fits;
    }

    // Scales the piece along the line between its two sockets until they are 'length' apart
    static void Stretch(RoomObject piece, float length)
    {
        Vector3 span = piece.sockets[1].position - piece.sockets[0].position;
        Vector3 axis = piece.transform.InverseTransformDirection(span).normalized;
        Vector3 stretch = Vector3.one + new Vector3(Mathf.Abs(axis.x), Mathf.Abs(axis.y), Mathf.Abs(axis.z)) * (length / span.magnitude - 1f);

        piece.transform.localScale = Vector3.Scale(piece.transform.localScale, stretch);
    }

    // Moves the piece so its socket sits on the target socket, facing it
    static void Align(RoomObject piece, Transform socket, Transform target)
    {
        float angle = Vector3.SignedAngle(socket.forward, -target.forward, Vector3.up);

        piece.transform.Rotate(0f, angle, 0f, Space.World);
        piece.transform.position += target.position - socket.position;
    }

    static bool Fits(RoomObject piece, List<Bounds> placed)
    {
        Bounds bounds = piece.GetBounds();
        bounds.Expand(-0.5f);

        return !placed.Exists(other => bounds.Intersects(other));
    }
}