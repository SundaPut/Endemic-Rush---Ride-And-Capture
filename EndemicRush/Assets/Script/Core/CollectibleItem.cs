using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    [SerializeField] private int value = 1;    
    [Header("Pengaturan Posisi")]
    [Tooltip("Berapa meter artefak ini harus diangkat dari aspal?")]
    public float spawnHeightOffset = 1f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (DistanceManager.Instance != null)
            {
                DistanceManager.Instance.AddCollectible(value);
                Debug.Log("Artefak diambil! Poin bertambah ke DistanceManager.");
            }
            gameObject.SetActive(false);
        }
    }

    void Update()
    {
        transform.Rotate(0, 100 * Time.deltaTime, 0);
    }
}