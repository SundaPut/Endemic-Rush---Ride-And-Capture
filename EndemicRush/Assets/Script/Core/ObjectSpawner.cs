using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class WeightedAnimalData
{
    public GameObject animalPrefab;
    
    [Tooltip("Semakin besar angkanya, semakin sering hewan ini muncul (Misal: Sapi = 50, Badak = 5)")]
    [Range(1, 100)]
    public int spawnWeight = 10; 
}

[System.Serializable]
public class BiomeAnimalData
{
    public BiomeType biome;
    public WeightedAnimalData[] animals;
}

public class ObjectSpawner : MonoBehaviour
{
    [Header("Pool Prefabs (Rintangan Darat)")]
    [SerializeField] private GameObject[] obstaclePrefabs;

    [Header("Pool Prefabs (Hewan Spesifik Bioma)")]
    [SerializeField] private BiomeAnimalData[] biomeAnimals;
    [SerializeField] private WeightedAnimalData[] defaultAnimals;

    [Header("Collectible / Artifact Settings")]
    [SerializeField] private GameObject[] artifactPrefabs;
    [Range(0, 1)] [SerializeField] private float artifactChance = 0.05f; 

    [Header("Air Obstacles (Burung/Pesawat)")]
    [SerializeField] private GameObject[] flyingPrefabs;
    [Range(0, 1)] [Tooltip("Peluang muncul rintangan udara per lajur")]
    [SerializeField] private float flyingChance = 0.1f; 
    [SerializeField] private float minFlyingHeight = 2.5f;
    [SerializeField] private float maxFlyingHeight = 4.0f;

    [Header("PCG Settings")]
    [Range(0, 1)] [SerializeField] private float chanceToSpawn = 0.6f;
    [Range(0, 1)] [Tooltip("Peluang sebuah slot rintangan digantikan oleh hewan")]
    [SerializeField] private float animalChance = 0.15f;
    [SerializeField] private float laneDistance = 2.5f;
    
    [Header("Fairness Filter")]
    [SerializeField] private int maxTallObstaclesPerRow = 1; 

    [Header("Spawn Layout")]
    [SerializeField] private float[] zSpawnPositions = new float[] { -5f, 5f };
    [SerializeField] private float randomZOffset = 1.5f;

    private int currentLanes;
    private BiomeType currentRoadBiome;
    private List<GameObject> activeObjects = new List<GameObject>();
    private static Dictionary<GameObject, List<GameObject>> objectPools = new Dictionary<GameObject, List<GameObject>>();
    private static Transform globalPoolContainer;
    private Transform spawnContainer;

    void Awake()
    {
        GameObject containerObj = new GameObject("-> Active Items");
        containerObj.transform.SetParent(this.transform);
        containerObj.transform.localPosition = Vector3.zero;
        spawnContainer = containerObj.transform;

        if (globalPoolContainer == null)
            globalPoolContainer = new GameObject("--- GLOBAL POOL GUDANG ---").transform;
    }

    public void PopulateRoad(int laneCount, BiomeType biome)
    {
        currentLanes = laneCount;
        currentRoadBiome = biome;
        SpawnProceduralItems();
    }

    public void ClearObjects()
    {
        foreach (GameObject obj in activeObjects)
        {
            if (obj != null && obj.transform.parent == spawnContainer)
            {
                obj.SetActive(false);
                obj.transform.SetParent(globalPoolContainer);
            }
        }
        activeObjects.Clear();
    }

    private WeightedAnimalData[] GetAnimalsForBiome(BiomeType biome)
    {
        foreach (BiomeAnimalData data in biomeAnimals)
        {
            if (data.biome == biome && data.animals.Length > 0)
                return data.animals;
        }
        return defaultAnimals;
    }

    private GameObject GetRandomAnimalWeighted(WeightedAnimalData[] availableAnimals)
    {
        if (availableAnimals == null || availableAnimals.Length == 0) return null;

        int totalWeight = 0;
        foreach (var data in availableAnimals) 
        {
            totalWeight += data.spawnWeight;
        }

        int randomValue = Random.Range(0, totalWeight);
        int currentWeight = 0;

        foreach (var data in availableAnimals)
        {
            currentWeight += data.spawnWeight;
            if (randomValue < currentWeight)
            {
                return data.animalPrefab;
            }
        }
        
        return availableAnimals[0].animalPrefab;
    }

    private void SpawnProceduralItems()
    {
        WeightedAnimalData[] availableAnimals = GetAnimalsForBiome(currentRoadBiome);

        foreach (float zBase in zSpawnPositions)
        {
            int safeLane = Random.Range(0, currentLanes);
            float randomizedZ = zBase + Random.Range(-randomZOffset, randomZOffset);

            bool[] occupiedLanes = new bool[currentLanes];
            occupiedLanes[safeLane] = true; 

            int tallObstaclesInThisRow = 0;

            for (int i = 0; i < currentLanes; i++)
            {
                bool spawnedArtifact = false;
                if (!occupiedLanes[i] && artifactPrefabs != null && artifactPrefabs.Length > 0)
                {
                    if (Random.value < artifactChance)
                    {
                        GameObject artifactPrefab = artifactPrefabs[Random.Range(0, artifactPrefabs.Length)];
                        float xPos = (i - (currentLanes - 1) / 2.0f) * laneDistance;

                        GameObject newArtifact = GetObjectFromPool(artifactPrefab);
                        SetupItemPosition(newArtifact, xPos, randomizedZ, false);
                        activeObjects.Add(newArtifact);

                        occupiedLanes[i] = true; 
                        spawnedArtifact = true;
                    }
                }
                if (spawnedArtifact) continue;

                bool spawnedFlying = false;
                if (!occupiedLanes[i] && flyingPrefabs != null && flyingPrefabs.Length > 0)
                {
                    if (Random.value < flyingChance) 
                    {
                        GameObject flyPrefab = flyingPrefabs[Random.Range(0, flyingPrefabs.Length)];
                        float xPos = (i - (currentLanes - 1) / 2.0f) * laneDistance;
                        
                        float randomY = Random.Range(minFlyingHeight, maxFlyingHeight);

                        GameObject newFlyObj = GetObjectFromPool(flyPrefab);
                        
                        SetupItemPosition(newFlyObj, xPos, randomizedZ, false, randomY);
                        activeObjects.Add(newFlyObj);

                        occupiedLanes[i] = true;
                        spawnedFlying = true;
                    }
                }
                if (spawnedFlying) continue;

                if (Random.value < chanceToSpawn)
                {
                    bool isAnimal = (Random.value < animalChance && availableAnimals != null && availableAnimals.Length > 0);
                    
                    GameObject prefab = null;
                    if (isAnimal)
                    {
                        prefab = GetRandomAnimalWeighted(availableAnimals);
                    }
                    else
                    {
                        prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
                    }

                    if (prefab == null) continue;

                    int requiredLanes = 1;
                    bool isTallObstacle = false;
                    bool isAreaTrap = false;

                    if (!isAnimal)
                    {
                        ObstacleInfo info = prefab.GetComponent<ObstacleInfo>();
                        if (info != null)
                        {
                            requiredLanes = info.laneWidth;
                            if (info.tipeRintangan == ObstacleType.TerlaluTinggi) isTallObstacle = true;
                            if (info.tipeRintangan == ObstacleType.JebakanArea) isAreaTrap = true;
                        }
                    }

                    if (occupiedLanes[i] && !isAreaTrap) continue;

                    bool hasSpace = true;
                    for (int j = 0; j < requiredLanes; j++)
                    {
                        if (i + j >= currentLanes) { hasSpace = false; break; }
                        if (occupiedLanes[i + j] && !isAreaTrap) { hasSpace = false; break; }
                    }

                    if (hasSpace && isTallObstacle)
                        if (tallObstaclesInThisRow >= maxTallObstaclesPerRow) hasSpace = false; 

                    if (hasSpace)
                    {
                        if (isTallObstacle) tallObstaclesInThisRow++;
                        for (int j = 0; j < requiredLanes; j++) occupiedLanes[i + j] = true;

                        float centerLaneIndex = i + (requiredLanes - 1) / 2.0f;
                        float xPos = (centerLaneIndex - (currentLanes - 1) / 2.0f) * laneDistance;

                        GameObject newObj = GetObjectFromPool(prefab);
                        SetupItemPosition(newObj, xPos, randomizedZ, isAnimal);
                        activeObjects.Add(newObj);

                        i += (requiredLanes - 1);
                    }
                }
            }
        }
    }

    private void SetupItemPosition(GameObject obj, float x, float z, bool isAnimal, float customY = 0f)
    {
        float yOffset = customY;
        
        if (isAnimal && obj.TryGetComponent(out AnimalMount mount)) 
        {
            yOffset = mount.spawnHeightOffset;
        }
        else if (!isAnimal) 
        {
            bool shouldRotate = true;
            
            if (obj.TryGetComponent(out ObstacleInfo info))
                if (info.tipeRintangan == ObstacleType.JebakanArea) shouldRotate = false;
            
            if (obj.TryGetComponent(out CollectibleItem collectible))
            {
                shouldRotate = false; 
                yOffset = collectible.spawnHeightOffset; 
            }

            if (customY > 0f)
            {
                shouldRotate = false;
                Vector3 currentRot = obj.transform.localEulerAngles;
                obj.transform.localRotation = Quaternion.Euler(currentRot.x, 180f, currentRot.z); 
            }
            else if (shouldRotate)
            {
                Vector3 currentRot = obj.transform.localEulerAngles;
                obj.transform.localRotation = Quaternion.Euler(currentRot.x, Random.Range(0f, 360f), currentRot.z);
            }
        }

        obj.transform.SetParent(spawnContainer);
        obj.transform.localPosition = new Vector3(x, yOffset, z);
    }

    private GameObject GetObjectFromPool(GameObject prefab)
    {
        if (!objectPools.ContainsKey(prefab)) objectPools[prefab] = new List<GameObject>();
        objectPools[prefab].RemoveAll(item => item == null);

        foreach (GameObject obj in objectPools[prefab])
        {
            if (!obj.activeInHierarchy)
            {
                obj.SetActive(true);
                return obj;
            }
        }

        GameObject newObj = Instantiate(prefab);
        objectPools[prefab].Add(newObj);
        return newObj;
    }
}