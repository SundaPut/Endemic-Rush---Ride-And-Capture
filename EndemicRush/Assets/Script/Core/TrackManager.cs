using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LevelStage
{
    public string stageName;
    public float minDistance;
    public int laneCount = 3;
    public GameObject[] roadPrefabs;
}

public class TrackManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Level Progression")]
    [SerializeField] private LevelStage[] stages;

    [Header("Settings")]
    [SerializeField] private float zSpawn = 0;
    [SerializeField] private float roadLength = 20f;
    [SerializeField] private int numberOfRoads = 5;
    [SerializeField] private float safeZone = 25f;

    [Header("Floating Origin (Anti-Jitter/Lag)")]
    [Tooltip("Setelah jarak berapa meter dunia akan ditarik mundur ke nol? (Rekomendasi: 3000)")]
    [SerializeField] private float shiftThreshold = 3000f;

    private List<GameObject> activeRoads = new List<GameObject>();
    private int currentStageIndex = 0;

    private Dictionary<GameObject, List<GameObject>> roadPools = new Dictionary<GameObject, List<GameObject>>();
    private Dictionary<GameObject, GameObject> roadToPrefabMap = new Dictionary<GameObject, GameObject>();

    // Memori total jarak yang sudah ditarik mundur
    private float totalShiftedZ = 0f;

    void Start()
    {
        if (stages.Length > 0 && playerMovement != null)
        {
            playerMovement.SetMaxLanes(stages[0].laneCount);
        }

        for (int i = 0; i < numberOfRoads; i++)
        {
            SpawnRoad(i == 0);
        }

        StartCoroutine(PrewarmFutureStages());
    }

    IEnumerator PrewarmFutureStages()
    {
        for (int s = 1; s < stages.Length; s++)
        {
            foreach (GameObject prefab in stages[s].roadPrefabs)
            {
                for (int i = 0; i < 5; i++)
                {
                    GameObject newRoad = Instantiate(prefab);
                    newRoad.SetActive(false);

                    if (!roadPools.ContainsKey(prefab)) roadPools[prefab] = new List<GameObject>();

                    roadPools[prefab].Add(newRoad);
                    roadToPrefabMap[newRoad] = prefab;

                    ObjectSpawner spawner = newRoad.GetComponent<ObjectSpawner>();
                    if (spawner != null)
                    {
                        // PERBAIKAN: Menambahkan jumlah lane dari stage ke dalam PopulateRoad
                        spawner.PopulateRoad(stages[s].laneCount);
                        spawner.ClearObjects();
                    }
                    yield return null;
                }
            }
        }
    }

    void Update()
    {
        CheckStageProgression();

        if (playerTransform.position.z - safeZone > (zSpawn - numberOfRoads * roadLength))
        {
            SpawnRoad(false);
            DeleteRoad();
        }

        // --- CEK FLOATING ORIGIN SETIAP FRAME ---
        if (playerTransform.position.z > shiftThreshold)
        {
            ShiftWorld();
        }
    }

    // --- FITUR UTAMA: MENARIK DUNIA MUNDUR ---
    void ShiftWorld()
    {
        float shiftAmount = playerTransform.position.z;

        UnityEngine.CharacterController cc = playerTransform.GetComponent<UnityEngine.CharacterController>();
        if (cc != null) cc.enabled = false;

        // Geser Player kembali ke titik 0
        playerTransform.position -= new Vector3(0, 0, shiftAmount);

        if (cc != null) cc.enabled = true;

        // 3. Geser semua jalan aktif agar posisinya tetap sama persis di depan mata pemain
        foreach (GameObject road in activeRoads)
        {
            road.transform.position -= new Vector3(0, 0, shiftAmount);
        }

        // 4. Kurangi target spawn berikutnya agar menyambung
        zSpawn -= shiftAmount;
        totalShiftedZ += shiftAmount;

        // 5. Beri tahu sistem Skor dan Kecepatan Player agar hitungannya tetap maju
        DistanceManager distMgr = FindFirstObjectByType<DistanceManager>();
        if (distMgr != null) distMgr.AddShiftedDistance(shiftAmount);
        
        // PERHATIAN: Pastikan fungsi ini sudah kamu tulis di PlayerMovement.cs!
        if (playerMovement != null) playerMovement.AddShiftedDistance(shiftAmount);

        Debug.Log($"[Floating Origin] Dunia ditarik mundur {shiftAmount}m secara rahasia! RAM & CPU Aman!");
    }

    void CheckStageProgression()
    {
        if (stages.Length == 0) return;

        if (currentStageIndex < stages.Length - 1)
        {
            float transitionTolerance = 20f;

            float absolutePlayerZ = playerTransform.position.z + totalShiftedZ;

            if (absolutePlayerZ >= stages[currentStageIndex + 1].minDistance - transitionTolerance)
            {
                currentStageIndex++;
                Debug.Log("MASUK AREA BARU: " + stages[currentStageIndex].stageName);

                if (playerMovement != null)
                {
                    playerMovement.SetMaxLanes(stages[currentStageIndex].laneCount);
                }

                StartCoroutine(CleanUpOldStagePoolsCoroutine());
            }
        }
    }

    IEnumerator CleanUpOldStagePoolsCoroutine()
    {
        List<GameObject> currentPrefabs = new List<GameObject>(stages[currentStageIndex].roadPrefabs);

        foreach (var kvp in roadPools)
        {
            GameObject originalPrefab = kvp.Key;
            List<GameObject> poolList = kvp.Value;

            if (!currentPrefabs.Contains(originalPrefab))
            {
                for (int i = poolList.Count - 1; i >= 0; i--)
                {
                    GameObject road = poolList[i];
                    if (road != null && !road.activeInHierarchy)
                    {
                        roadToPrefabMap.Remove(road);
                        Destroy(road);
                        poolList.RemoveAt(i);
                        yield return null;
                    }
                }
            }
        }
    }

    GameObject GetRoadFromPool(GameObject prefab)
    {
        if (!roadPools.ContainsKey(prefab)) roadPools[prefab] = new List<GameObject>();

        foreach (GameObject road in roadPools[prefab])
        {
            if (!road.activeInHierarchy)
            {
                road.SetActive(true);
                return road;
            }
        }

        GameObject newRoad = Instantiate(prefab);
        roadPools[prefab].Add(newRoad);
        roadToPrefabMap[newRoad] = prefab;

        return newRoad;
    }

    void SpawnRoad(bool isFirstRoad)
    {
        if (stages.Length == 0) return;

        int stageToSpawn = 0;

        float absoluteSpawnZ = zSpawn + totalShiftedZ;

        for (int i = 0; i < stages.Length; i++)
        {
            if (absoluteSpawnZ >= stages[i].minDistance)
            {
                stageToSpawn = i;
            }
        }

        LevelStage currentStage = stages[stageToSpawn];
        GameObject prefabToSpawn;

        if (isFirstRoad && currentStage.roadPrefabs.Length > 0)
        {
            prefabToSpawn = currentStage.roadPrefabs[0];
        }
        else
        {
            prefabToSpawn = currentStage.roadPrefabs[Random.Range(0, currentStage.roadPrefabs.Length)];
        }

        GameObject go = GetRoadFromPool(prefabToSpawn);

        go.transform.position = transform.forward * zSpawn;
        go.transform.rotation = transform.rotation;
        go.transform.SetParent(transform);

        ObjectSpawner spawner = go.GetComponent<ObjectSpawner>();
        if (spawner != null)
        {
            spawner.ClearObjects();
            
            if (!isFirstRoad) 
            {
                spawner.PopulateRoad(currentStage.laneCount); 
            }
        }

        activeRoads.Add(go);
        zSpawn += roadLength;
    }

    void DeleteRoad()
    {
        GameObject oldRoad = activeRoads[0];
        activeRoads.RemoveAt(0);

        ObjectSpawner spawner = oldRoad.GetComponent<ObjectSpawner>();
        if (spawner != null) spawner.ClearObjects();

        if (roadToPrefabMap.TryGetValue(oldRoad, out GameObject originalPrefab))
        {
            bool stillNeeded = false;
            foreach (GameObject p in stages[currentStageIndex].roadPrefabs)
            {
                if (p == originalPrefab)
                {
                    stillNeeded = true;
                    break;
                }
            }

            if (stillNeeded)
            {
                oldRoad.SetActive(false);
            }
            else
            {
                if (roadPools.ContainsKey(originalPrefab)) roadPools[originalPrefab].Remove(oldRoad);
                roadToPrefabMap.Remove(oldRoad);
                Destroy(oldRoad);
            }
        }
        else
        {
            Destroy(oldRoad);
        }
    }
}