using UnityEngine;
using UnityEngine.UI; 

public class FloatingIcon : MonoBehaviour
{
    [Header("Pengaturan Animasi Melayang")]
    [Tooltip("Seberapa cepat ikon naik-turun")]
    [SerializeField] private float kecepatanAnimasi = 5f;
    [Tooltip("Seberapa tinggi jarak pantulannya")]
    [SerializeField] private float tinggiPantulan = 0.2f;

    [Header("Visual Ikon (UI Image)")]
    public Image iconImage;
    public Sprite spriteSakit;
    public Sprite spriteSehat;

    private Vector3 posisiAwal;
    private Transform kameraUtama;
    private bool statusSudahDiatur = false;

    void Start()
    {
        posisiAwal = transform.localPosition;
        if (Camera.main != null) kameraUtama = Camera.main.transform;
        
        if (!statusSudahDiatur)
        {
            SetSakit();
        }
    }

    void Update()
    {
        float posisiYBaru = posisiAwal.y + Mathf.Sin(Time.time * kecepatanAnimasi) * tinggiPantulan;
        transform.localPosition = new Vector3(posisiAwal.x, posisiYBaru, posisiAwal.z);

        if (kameraUtama != null)
        {
            transform.rotation = Quaternion.LookRotation(transform.position - kameraUtama.position);
        }
    }

    public void SetSehat()
    {
        statusSudahDiatur = true;
        if (iconImage != null && spriteSehat != null)
        {
            iconImage.sprite = spriteSehat;
        }
    }

    public void SetSakit()
    {
        statusSudahDiatur = true;
        if (iconImage != null && spriteSakit != null)
        {
            iconImage.sprite = spriteSakit;
        }
    }
}