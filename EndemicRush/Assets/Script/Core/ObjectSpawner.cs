using UnityEngine;
using System.Collections.Generic;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Pool Prefabs")]
    [SerializeField] private GameObject[] obstaclePrefabs;
    [SerializeField] private GameObject[] animalPrefabs;

    [Header("PCG Settings")]
    [Range(0, 1)] [SerializeField] private float chanceToSpawn = 0.6f;
    [Range(0, 1)] [SerializeField] private float animalChance = 0.15f;
    [SerializeField] private float laneDistance = 2.5f;

    [Header("Spawn Layout")]
    [SerializeField] private float[] zSpawnPositions = new float[] { -5f, 5f };
    [SerializeField] private float randomZOffset = 1.5f;

    private int currentLanes;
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

    // Fungsi Inti PCG: Dipanggil oleh TrackManager dengan jumlah lajur dinamis
    public void PopulateRoad(int laneCount)
    {
        currentLanes = laneCount;
        SpawnProceduralItems();
    }

    public void ClearObjects()
    {
        foreach (GameObject obj in activeObjects)
        {
            // CEK KEPEMILIKAN: Pastikan objek tidak null DAN masih menempel di jalan (spawnContainer)
            if (obj != null && obj.transform.parent == spawnContainer)
            {
                obj.SetActive(false);
                obj.transform.SetParent(globalPoolContainer);
            }
        }
        activeObjects.Clear();
    }

    private void SpawnProceduralItems()
    {
        foreach (float zBase in zSpawnPositions)
        {
            // Algoritma PCG: Pastikan selalu ada satu lajur aman (Safe Lane) agar game bisa dimenangkan
            int safeLane = Random.Range(0, currentLanes);
            float randomizedZ = zBase + Random.Range(-randomZOffset, randomZOffset);

            for (int i = 0; i < currentLanes; i++)
            {
                if (i == safeLane) continue; // Lewati lajur aman

                if (Random.value < chanceToSpawn)
                {
                    // Kalkulasi X secara Prosedural: (i - (Total/2)) * Jarak
                    float xPos = (i - (currentLanes - 1) / 2.0f) * laneDistance;
                    
                    // Randomisasi Item: Pilih antara rintangan atau hewan untuk Mounting System
                    bool isAnimal = (Random.value < animalChance && animalPrefabs.Length > 0);
                    GameObject prefab = isAnimal ? animalPrefabs[Random.Range(0, animalPrefabs.Length)] : obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];

                    GameObject newObj = GetObjectFromPool(prefab);
                    SetupItemPosition(newObj, xPos, randomizedZ, isAnimal);
                    activeObjects.Add(newObj);
                }
            }
        }
    }

    private void SetupItemPosition(GameObject obj, float x, float z, bool isAnimal)
    {
        float yOffset = 0f;
        if (isAnimal)
        {
            if (obj.TryGetComponent(out AnimalMount mount)) yOffset = mount.spawnHeightOffset;
        }
        else
        {
            obj.transform.Rotate(0, Random.Range(0, 360), 0);
        }

        obj.transform.SetParent(spawnContainer);
        obj.transform.localPosition = new Vector3(x, yOffset, z);
    }

    private GameObject GetObjectFromPool(GameObject prefab)
    {
        if (!objectPools.ContainsKey(prefab)) objectPools[prefab] = new List<GameObject>();
        
        // PEMBERSIHAN PENTING: Hapus ingatan tentang rintangan yang sudah musnah ditabrak Badak atau saat scene Restart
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