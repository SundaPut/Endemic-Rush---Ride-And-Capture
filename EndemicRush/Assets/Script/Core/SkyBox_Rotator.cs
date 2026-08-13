using UnityEngine;

public class SkyboxRotator : MonoBehaviour
{
    [Header("Pengaturan Awan")]
    [Tooltip("Kecepatan putaran awan/langit. Angka positif muter ke kanan, negatif ke kiri.")]
    [SerializeField] private float kecepatanPutaran = 1.2f;

    void Update()
    {
        RenderSettings.skybox.SetFloat("_Rotation", Time.unscaledTime * kecepatanPutaran);
    }
}