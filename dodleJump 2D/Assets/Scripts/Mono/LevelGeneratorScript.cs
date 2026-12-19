using UnityEngine;

public class LevelGeneratorScript : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform playerT;
    [SerializeField]
    private GameObject[] platformPrefabs;
    [SerializeField]
    private BonusCreator bonusCreator;

    [Header("SpawnArea")]
    [SerializeField]
    private float minYGap = 2.2f;
    [SerializeField]
    private float maxYGap = 4f;
    [SerializeField]
    private float spawnAheadDist = 12f;
    [Header("Variables")]
    [SerializeField]
    private float basicPlatformSpawnChance = 0.9f;

    private float highestY;
    private Camera mainCam;
    private float minX = -2.2f;
    private float maxX = 2.2f;

    private void Start()
    {
        mainCam = Camera.main;
        float baseY = playerT.position.y;
        highestY = baseY - 2f;
   
        CalculateSpawnBoundsX();

        SpawnUntil(baseY + spawnAheadDist);
    }
    private void Update()
    {
        //if (platformPrefab == null) { return; }
        float topEdge = Camera.main.transform.position.y + Camera.main.orthographicSize;

        float desiredTop = topEdge + spawnAheadDist;
        if (highestY < topEdge)
        {
            highestY = topEdge;
        }
     SpawnUntil(desiredTop);
    }



    private void SpawnUntil(float targetY)
    {
        float safeMinGap = Mathf.Max(0.2f, minYGap);
        float safeMaxGap = Mathf.Max(safeMinGap, maxYGap);
        int safetyCounter = 0;

        while (highestY < targetY && safetyCounter < 200)
        { 
          highestY += Random.Range(safeMinGap, safeMaxGap);
          float randX = Random.Range(minX, maxX);


            var platform = Instantiate(platformPrefabs[GetPlatformIndex()], new Vector3(randX, highestY, 0f), Quaternion.identity);

            bonusCreator.TrySpawn(platform.transform);

            safetyCounter++;
        }
    }
    private int GetPlatformIndex()
    { 
       if (platformPrefabs.Length == 1) return 0;
       if (Random.value < basicPlatformSpawnChance) return 0;
       
        return Random.Range(1, platformPrefabs.Length);
    }
    private void CalculateSpawnBoundsX()
    {
     float halfWidth = mainCam.orthographicSize * mainCam.aspect;
     minX = -halfWidth;
     maxX = halfWidth;
    }



}
