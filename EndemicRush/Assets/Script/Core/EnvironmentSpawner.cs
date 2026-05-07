using UnityEngine;
using System.Collections.Generic;

public class EnvironmentSpawner : MonoBehaviour
{
    [Header("Environment Prefabs")]
    [SerializeField] private GameObject[] environmentPrefabs;
    
    [Header("Wadah Tatakan (Drag & Drop ke sini)")]
    [SerializeField] private Transform leftPlatform; 
    [SerializeField] private Transform rightPlatform;
    
    [Header("Spawn Settings (Natural Look)")]
    [SerializeField] private float environmentSpacing = 10f; 
    [SerializeField] private int minItemsPerCluster = 1;
    [SerializeField] private int maxItemsPerCluster = 3;

    // --- FITUR BARU: BATAS AMAN JALAN ---
    [Header("Batas Aman Jalan (PENTING)")]
    [Tooltip("Jarak aman dari tengah jalan (X=0). Objek tidak akan berani masuk ke area ini.")]
    [SerializeField] private float roadClearance = 3.5f; 
    
    [Header("Randomization (Biar Tidak Kaku)")]
    [SerializeField] private float minScale = 0.8f;
    [SerializeField] private float maxScale = 1.3f;
    [SerializeField] private float randomZSpread = 3f;

    private List<GameObject> activeEnvironments = new List<GameObject>();
    private static Dictionary<GameObject, List<GameObject>> envPools = new Dictionary<GameObject, List<GameObject>>();
    private static Transform envPoolContainer;
    private Transform spawnContainer;

    void Awake()
    {
        GameObject containerObj = new GameObject("-> Active Environments");
        containerObj.transform.SetParent(this.transform);
        containerObj.transform.localPosition = Vector3.zero;
        spawnContainer = containerObj.transform;

        if (envPoolContainer == null)
            envPoolContainer = new GameObject("--- ENV POOL GUDANG ---").transform;
    }

    public void PopulateEnvironment(float roadLength)
    {
        if (environmentPrefabs == null || environmentPrefabs.Length == 0) return;
        if (leftPlatform == null || rightPlatform == null) return;

        float leftX = 0f, rightX = 0f;
        float leftWidth = 4f, rightWidth = 4f; 

        if (leftPlatform.TryGetComponent<Renderer>(out Renderer leftRenderer)) {
            leftX = spawnContainer.InverseTransformPoint(leftRenderer.bounds.center).x;
            leftWidth = leftRenderer.bounds.size.x;
        } else leftX = leftPlatform.localPosition.x;

        if (rightPlatform.TryGetComponent<Renderer>(out Renderer rightRenderer)) {
            rightX = spawnContainer.InverseTransformPoint(rightRenderer.bounds.center).x;
            rightWidth = rightRenderer.bounds.size.x;
        } else rightX = rightPlatform.localPosition.x;

        for (float z = 0; z < roadLength; z += environmentSpacing)
        {
            // --- SPAWN DI KIRI ---
            int leftSpawnCount = Random.Range(minItemsPerCluster, maxItemsPerCluster + 1);
            for (int i = 0; i < leftSpawnCount; i++) {
                float randomX = leftX + Random.Range(-leftWidth / 2f, leftWidth / 2f);
                
                // SISTEM PENAHAN: Paksa X agar mentok di batas aman Kiri (-roadClearance)
                randomX = Mathf.Min(randomX, -roadClearance); 

                float randomZ = z + Random.Range(-randomZSpread, randomZSpread);
                
                GameObject obj = GetEnvironmentFromPool(environmentPrefabs[Random.Range(0, environmentPrefabs.Length)]);
                SetupEnvironmentPosition(obj, randomX, randomZ);
                activeEnvironments.Add(obj);
            }

            // --- SPAWN DI KANAN ---
            int rightSpawnCount = Random.Range(minItemsPerCluster, maxItemsPerCluster + 1);
            for (int i = 0; i < rightSpawnCount; i++) {
                float randomX = rightX + Random.Range(-rightWidth / 2f, rightWidth / 2f);
                
                // SISTEM PENAHAN: Paksa X agar mentok di batas aman Kanan (roadClearance)
                randomX = Mathf.Max(randomX, roadClearance); 

                float randomZ = z + Random.Range(-randomZSpread, randomZSpread);
                
                GameObject obj = GetEnvironmentFromPool(environmentPrefabs[Random.Range(0, environmentPrefabs.Length)]);
                SetupEnvironmentPosition(obj, randomX, randomZ);
                activeEnvironments.Add(obj);
            }
        }
    }

    public void ClearEnvironments()
    {
        foreach (GameObject obj in activeEnvironments)
        {
            if (obj != null)
            {
                obj.SetActive(false);
                obj.transform.SetParent(envPoolContainer);
            }
        }
        activeEnvironments.Clear();
    }

    private void SetupEnvironmentPosition(GameObject obj, float x, float z)
    {
        obj.transform.SetParent(spawnContainer);
        obj.transform.localPosition = new Vector3(x, 0, z);
        
        obj.transform.localRotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
        
        float randomScale = Random.Range(minScale, maxScale);
        obj.transform.localScale = new Vector3(randomScale, randomScale, randomScale);
    }

    private GameObject GetEnvironmentFromPool(GameObject prefab)
    {
        if (!envPools.ContainsKey(prefab)) envPools[prefab] = new List<GameObject>();
        envPools[prefab].RemoveAll(item => item == null);

        foreach (GameObject obj in envPools[prefab])
        {
            if (!obj.activeInHierarchy)
            {
                obj.SetActive(true);
                return obj;
            }
        }

        GameObject newObj = Instantiate(prefab);
        envPools[prefab].Add(newObj);
        return newObj;
    }
}