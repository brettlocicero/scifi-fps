using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RegionSO", menuName = "Scriptable Objects/RegionSO")]
public class RegionSO : ScriptableObject
{
    public string regionName = "Unnamed Region";

    [Header("")]
    public RoomObject[] rooms;
    public RoomObject hallway;
    public RoomObject entranceRoom;

    [Header("Settings")]
    public int roomCount = 10;
    public Vector2 hallwayLength = new(16f, 48f);
    [Range(0f, 1f)] public float directChance = 0.25f;

    public GameObject GenerateRegionFloor(int floorLevel)
    {
        Transform floor = new GameObject($"Floor {floorLevel}").transform;
        List<Transform> openSockets = new();
        List<RoomObject> placed = new();

        RoomObject entrance = Instantiate(entranceRoom, floor);
        entrance.name = "Entrance";
        openSockets.AddRange(entrance.sockets);
        placed.Add(entrance);

        // The entrance and the exit both count towards roomCount
        int roomsPlaced = 1;
        int attempts = roomCount * 20;

        while (roomsPlaced < roomCount - 1 && openSockets.Count > 0 && attempts-- > 0)
        {
            RoomObject prefab = rooms[Random.Range(0, rooms.Length)];
            Transform socket = openSockets[Random.Range(0, openSockets.Count)];

            // A dead end is only allowed while other sockets are still open, so the floor can't stall
            if (openSockets.Count + prefab.sockets.Length > 2 && TryConnect(floor, socket, prefab, openSockets, placed, out _))
            {
                roomsPlaced++;
            }
        }

        PlaceExit(floor, entrance.transform.position, openSockets, placed);

        return floor.gameObject;
    }

    // Tries the open sockets furthest from the entrance first
    void PlaceExit(Transform floor, Vector3 start, List<Transform> openSockets, List<RoomObject> placed)
    {
        openSockets.Sort((a, b) => Vector3.Distance(b.position, start).CompareTo(Vector3.Distance(a.position, start)));

        foreach (Transform socket in openSockets.ToArray())
        {
            if (TryConnect(floor, socket, entranceRoom, openSockets, placed, out RoomObject exit))
            {
                exit.name = "Exit";
                return;
            }
        }

        Debug.LogWarning("Could not place an exit");
    }

    bool TryConnect(Transform floor, Transform socket, RoomObject prefab, List<Transform> openSockets, List<RoomObject> placed, out RoomObject room)
    {
        RoomObject owner = socket.GetComponentInParent<RoomObject>();
        RoomObject hall = Random.Range(0f, 1f) < directChance ? null : Instantiate(hallway, floor);
        room = Instantiate(prefab, floor);
        Transform entry = room.sockets[Random.Range(0, room.sockets.Length)];
        Transform end = socket;

        if (hall)
        {
            Stretch(hall, Random.Range(hallwayLength.x, hallwayLength.y));
            Align(hall, hall.sockets[0], socket);
            end = hall.sockets[1];
        }

        Align(room, entry, end);

        bool fits = (!hall || Fits(hall, placed, owner)) && Fits(room, placed, hall ? hall : owner);

        if (fits)
        {
            openSockets.Remove(socket);
            openSockets.AddRange(room.sockets);
            openSockets.Remove(entry);
            placed.Add(room);

            if (hall) placed.Add(hall);
        }

        else
        {
            DestroyImmediate(room.gameObject);

            if (hall) DestroyImmediate(hall.gameObject);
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

    // The piece it is attached to is skipped, because attached bounds always touch (and overlap on round rooms)
    static bool Fits(RoomObject piece, List<RoomObject> placed, RoomObject neighbour)
    {
        Bounds bounds = piece.GetBounds();
        bounds.Expand(-0.5f);

        return !placed.Exists(other => other != neighbour && bounds.Intersects(other.GetBounds()));
    }
}