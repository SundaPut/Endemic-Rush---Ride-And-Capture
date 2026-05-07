using UnityEngine;
using System.Collections.Generic;

// --- 1. TAMBAHKAN KATEGORI GENRE (BIOME) ---
public enum BiomeType
{
    Umum,   // Bisa muncul di mana saja
    Hutan,
    Kota,
    Gurun
}

[System.Serializable]
public class LevelStage
{
    public string stageName = "Stage 1";
    public BiomeType stageBiome = BiomeType.Kota; // Genre untuk stage ini
    public GameObject roadPrefab;
    public int laneCount = 3;
    public float distanceToNextStage = 500f; 
}

// --- 2. DATA UNTUK BANGUNAN SPESIAL ---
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

    // --- 3. PENGATURAN LANDMARK / BANGUNAN SPESIAL ---
    [Header("Landmark / Special Building")]
    public LandmarkData[] landmarks;
    [Tooltip("Minimal jalan yang dilewati sebelum bangunan spesial boleh muncul")]
    public int minRoadsForLandmark = 7;
    [Tooltip("Maksimal jalan yang dilewati agar bangunan spesial pasti muncul")]
    public int maxRoadsForLandmark = 12;
    [Tooltip("Jarak dari tengah jalan (X). Angka pertama untuk Kiri, kedua untuk Kanan.")]
    public float[] landmarkXPositions = new float[] { -15f, 15f }; 

    private int roadsSinceLastLandmark = 0;
    private int nextLandmarkTarget = 0;
    // ------------------------------------------------

    private List<GameObject> activeRoads = new List<GameObject>();
    private float spawnZ = 0f;
    private float totalDistanceTraveled = 0f;
    private Vector3 lastPlayerPosition;

    void Start()
    {
        spawnZ = startSpawnZ;

        // Acak target kemunculan bangunan pertama kali
        nextLandmarkTarget = Random.Range(minRoadsForLandmark, maxRoadsForLandmark + 1);

        if (stages.Length > 0)
            currentStage = stages[0];

        if (playerTransform != null)
            lastPlayerPosition = playerTransform.position;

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
        GameObject go = Instantiate(currentStage.roadPrefab, new Vector3(0, 0, spawnZ), Quaternion.identity);
        go.transform.SetParent(this.transform); 

        RoadSegment roadInfo = go.GetComponent<RoadSegment>();
        float currentRoadLength = (roadInfo != null) ? roadInfo.roadLength : 60f;

        ObjectSpawner spawner = go.GetComponent<ObjectSpawner>();
        EnvironmentSpawner envSpawner = go.GetComponent<EnvironmentSpawner>();

        if (spawner != null)
        {
            spawner.ClearObjects();
            if (!isFirstRoad) spawner.PopulateRoad(currentStage.laneCount); 
        }

        if (envSpawner != null)
        {
            envSpawner.ClearEnvironments();
            envSpawner.PopulateEnvironment(currentRoadLength); 
        }

        // --- SISTEM PEMANGGIL BANGUNAN SPESIAL ---
        if (!isFirstRoad)
        {
            roadsSinceLastLandmark++;
            if (roadsSinceLastLandmark >= nextLandmarkTarget)
            {
                SpawnLandmark(go.transform, currentRoadLength, currentStage.stageBiome);
                roadsSinceLastLandmark = 0; // Reset hitungan
                nextLandmarkTarget = Random.Range(minRoadsForLandmark, maxRoadsForLandmark + 1); // Acak target berikutnya
            }
        }
        // -----------------------------------------

        activeRoads.Add(go);
        spawnZ += currentRoadLength;
    }

    // --- FUNGSI MENCETAK BANGUNAN SPESIAL ---
    private void SpawnLandmark(Transform roadTransform, float roadLength, BiomeType currentBiome)
    {
        if (landmarks == null || landmarks.Length == 0) return;

        // 1. Saring/Filter bangunan yang cocok dengan Genre Stage saat ini (Atau yang berstatus Umum)
        List<GameObject> validLandmarks = new List<GameObject>();
        foreach (LandmarkData lm in landmarks)
        {
            if (lm.biomeTujuan == currentBiome || lm.biomeTujuan == BiomeType.Umum)
            {
                validLandmarks.Add(lm.prefab);
            }
        }

        // Jika tidak ada bangunan yang cocok untuk genre ini, batalkan
        if (validLandmarks.Count == 0) return; 

        // 2. Pilih salah satu secara acak
        GameObject selectedPrefab = validLandmarks[Random.Range(0, validLandmarks.Count)];

        // 3. Tentukan letaknya di Kiri atau Kanan
        float xPos = landmarkXPositions[Random.Range(0, landmarkXPositions.Length)];
        
        // Taruh di titik tengah aspal tersebut
        float zPos = roadLength / 2f; 

        // 4. Munculkan dan jadikan Child dari Jalan agar ikut terhapus otomatis
        GameObject newLandmark = Instantiate(selectedPrefab);
        newLandmark.transform.SetParent(roadTransform);
        newLandmark.transform.localPosition = new Vector3(xPos, 0, zPos);

        // 5. Putar rotasi agar bangunan menghadap ke jalan
        if (xPos > 0) 
            newLandmark.transform.localRotation = Quaternion.Euler(0, -90, 0); // Kanan menghadap Kiri
        else 
            newLandmark.transform.localRotation = Quaternion.Euler(0, 90, 0); // Kiri menghadap Kanan
    }

    private void DeleteRoad()
    {
        GameObject oldestRoad = activeRoads[0];
        activeRoads.RemoveAt(0);
        Destroy(oldestRoad); 
        // Catatan: Bangunan Landmark akan otomatis hancur karena ia adalah Child dari oldestRoad. Tidak perlu diurus manual!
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