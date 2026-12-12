using UnityEngine;

public class RegionGenerator : MonoBehaviour
{
    [SerializeField] RegionSO testRegion;

    RegionSO region;
    GameObject floor;
    int floorLevel = 0;

    void Start()
    {
        EnterRegion(testRegion);
    }

    public void EnterRegion(RegionSO region)
    {
        floorLevel = 0;
        this.region = region;

        // Generate first floor
        GenerateFloor();
    }

    public void GenerateNextFloor()
    {
        floorLevel++;
        GenerateFloor();
    }

    void GenerateFloor()
    {
        if (floor) Destroy(floor);

        floor = region.GenerateRegionFloor(floorLevel);
    }
}