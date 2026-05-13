using UnityEngine;
using System.Collections.Generic;

public enum BiomeType {Umum,Hutan,HutanHujan,Gurun}

[System.Serializable]
public class LevelStage
{
    public string stageName = "Stage 1";
    public BiomeType stageBiome = BiomeType.Hutan; 
    public GameObject roadPrefab;
    public int laneCount = 3;
    public float distanceToNextStage = 500f; 
}

[System.Serializable]
public class LandmarkData
{
    public string namaBangunan = "Gedung A";
    public GameObject prefab;
    public BiomeType biomeTujuan; 
}

public class TrackManager : MonoBehaviour
{
    [Header("Player & Core System")]
    public Transform playerTransform;
    public PlayerMovement playerScript; 
    public float safeZone = 30f; 
    public int initialRoadsToSpawn = 5; 
    public float startSpawnZ = -20f; 

    [Header("Floating Origin Settings")]
    public float shiftThreshold = 1000f; 

    [Header("Stage Settings")]
    public LevelStage[] stages;
    private int currentStageIndex = 0;
    private LevelStage currentStage;

    [Header("Special Roads (Sungai/Jembatan)")]
    public GameObject specialRoadPrefab; 
    [Tooltip("Minimal jalan aspal yang dilewati sebelum sungai boleh muncul")]
    public int minRoadsForSpecial = 5;
    [Tooltip("Maksimal jalan aspal yang dilewati agar sungai pasti muncul")]
    public int maxRoadsForSpecial = 10;
    
    private int roadsSinceLastSpecial = 0;
    private int nextSpecialTarget = 0;

    [Header("Landmark / Special Building")]
    public LandmarkData[] landmarks;
    public int minRoadsForLandmark = 7;
    public int maxRoadsForLandmark = 12;
    public float[] landmarkXPositions = new float[] { -15f, 15f }; 

    private int roadsSinceLastLandmark = 0;
    private int nextLandmarkTarget = 0;

    private List<GameObject> activeRoads = new List<GameObject>();
    private float spawnZ = 0f;
    private float totalDistanceTraveled = 0f;
    private Vector3 lastPlayerPosition;

    void Start()
    {
        spawnZ = startSpawnZ;

        nextLandmarkTarget = Random.Range(minRoadsForLandmark, maxRoadsForLandmark + 1);
        nextSpecialTarget = Random.Range(minRoadsForSpecial, maxRoadsForSpecial + 1); // Acak target sungai

        if (stages.Length > 0) currentStage = stages[0];
        if (playerTransform != null) lastPlayerPosition = playerTransform.position;

        for (int i = 0; i < initialRoadsToSpawn; i++)
        {
            SpawnRoad(i == 0); 
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        CalculateTrueDistance();
        CheckStageProgression();

        foreach (GameObject road in activeRoads)
        {
            float roadStartZ = road.transform.position.z;
            RoadSegment info = road.GetComponent<RoadSegment>();
            
            float length = (info != null) ? info.roadLength : 60f;
            int lanes = (info != null) ? info.laneCount : 3;

            if (playerTransform.position.z >= roadStartZ && playerTransform.position.z <= roadStartZ + length)
            {
                if (playerScript != null) playerScript.UpdateLaneSystem(lanes); 
                break; 
            }
        }

        if (activeRoads.Count > 0)
        {
            GameObject oldestRoad = activeRoads[0];
            RoadSegment roadInfo = oldestRoad.GetComponent<RoadSegment>();
            float currentRoadLength = (roadInfo != null) ? roadInfo.roadLength : 60f; 

            if (playerTransform.position.z > oldestRoad.transform.position.z + currentRoadLength + safeZone)
            {
                SpawnRoad(false);
                DeleteRoad();
            }
        }

        if (playerTransform.position.z > shiftThreshold)
        {
            ShiftWorld();
        }
    }

    private void SpawnRoad(bool isFirstRoad)
    {
        // --- LOGIKA PEMILIHAN JALAN (Aspal vs Sungai) ---
        GameObject prefabToSpawn = currentStage.roadPrefab;

        if (!isFirstRoad && specialRoadPrefab != null)
        {
            roadsSinceLastSpecial++;
            if (roadsSinceLastSpecial >= nextSpecialTarget)
            {
                prefabToSpawn = specialRoadPrefab; // Ganti aspal dengan sungai!
                roadsSinceLastSpecial = 0;
                nextSpecialTarget = Random.Range(minRoadsForSpecial, maxRoadsForSpecial + 1);
            }
        }
        // ------------------------------------------------

        GameObject go = Instantiate(prefabToSpawn, new Vector3(0, 0, spawnZ), Quaternion.identity);
        go.transform.SetParent(this.transform); 

        RoadSegment roadInfo = go.GetComponent<RoadSegment>();
        float currentRoadLength = (roadInfo != null) ? roadInfo.roadLength : 60f;

        ObjectSpawner spawner = go.GetComponent<ObjectSpawner>();
        EnvironmentSpawner envSpawner = go.GetComponent<EnvironmentSpawner>();

        // Catatan: Jika Prefab Sungai-mu sengaja tidak diberi ObjectSpawner, kode ini tidak akan error (akan dilewati secara aman)
        if (spawner != null)
        {
            spawner.ClearObjects();
            if (!isFirstRoad) spawner.PopulateRoad(currentStage.laneCount, currentStage.stageBiome); 
        }

        if (envSpawner != null)
        {
            envSpawner.ClearEnvironments();
            envSpawner.PopulateEnvironment(currentRoadLength); 
        }

        if (!isFirstRoad && prefabToSpawn != specialRoadPrefab) // Jangan taruh landmark besar di atas air sungai
        {
            roadsSinceLastLandmark++;
            if (roadsSinceLastLandmark >= nextLandmarkTarget)
            {
                SpawnLandmark(go.transform, currentRoadLength, currentStage.stageBiome);
                roadsSinceLastLandmark = 0; 
                nextLandmarkTarget = Random.Range(minRoadsForLandmark, maxRoadsForLandmark + 1); 
            }
        }

        activeRoads.Add(go);
        spawnZ += currentRoadLength;
    }

    private void SpawnLandmark(Transform roadTransform, float roadLength, BiomeType currentBiome)
    {
        if (landmarks == null || landmarks.Length == 0) return;

        List<GameObject> validLandmarks = new List<GameObject>();
        foreach (LandmarkData lm in landmarks)
        {
            if (lm.biomeTujuan == currentBiome || lm.biomeTujuan == BiomeType.Umum) validLandmarks.Add(lm.prefab);
        }

        if (validLandmarks.Count == 0) return; 

        GameObject selectedPrefab = validLandmarks[Random.Range(0, validLandmarks.Count)];
        float xPos = landmarkXPositions[Random.Range(0, landmarkXPositions.Length)];
        float zPos = roadLength / 2f; 

        GameObject newLandmark = Instantiate(selectedPrefab);
        newLandmark.transform.SetParent(roadTransform);
        newLandmark.transform.localPosition = new Vector3(xPos, 0, zPos);

        if (xPos > 0) newLandmark.transform.localRotation = Quaternion.Euler(0, -90, 0); 
        else newLandmark.transform.localRotation = Quaternion.Euler(0, 90, 0); 
    }

    private void DeleteRoad()
    {
        GameObject oldestRoad = activeRoads[0];
        activeRoads.RemoveAt(0);
        Destroy(oldestRoad); 
    }

    private void CalculateTrueDistance()
    {
        float distanceMoved = playerTransform.position.z - lastPlayerPosition.z;
        if (distanceMoved > 0) totalDistanceTraveled += distanceMoved;
        lastPlayerPosition = playerTransform.position;
    }

    private void CheckStageProgression()
    {
        if (currentStageIndex < stages.Length - 1)
        {
            if (totalDistanceTraveled > currentStage.distanceToNextStage)
            {
                currentStageIndex++;
                currentStage = stages[currentStageIndex];
                totalDistanceTraveled = 0f; 
                Debug.Log("Level Up! Pindah ke: " + currentStage.stageName + " | Genre: " + currentStage.stageBiome);
            }
        }
    }

    private void ShiftWorld()
    {
        CharacterController cc = playerTransform.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        
        Vector3 playerPos = playerTransform.position;
        playerPos.z -= shiftThreshold;
        playerTransform.position = playerPos;
        lastPlayerPosition = playerPos; 
        
        if (cc != null) cc.enabled = true;

        foreach (GameObject road in activeRoads)
        {
            Vector3 roadPos = road.transform.position;
            roadPos.z -= shiftThreshold;
            road.transform.position = roadPos;
        }

        spawnZ -= shiftThreshold;

        if (playerScript != null) playerScript.AddShiftedDistance(shiftThreshold);
        DistanceManager distManager = FindFirstObjectByType<DistanceManager>();
        if (distManager != null) distManager.AddShiftedDistance(shiftThreshold);
    }
}