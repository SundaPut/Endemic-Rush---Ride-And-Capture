using UnityEngine;

public class DynamicEntity : MonoBehaviour
{
    public enum MovementStyle { Diam, LariMenjauh, SerudukMendekat, NyeberangKanan, NyeberangKiri, TerbangMelintas }

    [Header("Pengaturan Gerak")]
    [Tooltip("Pilih bagaimana objek ini bergerak saat pemain mendekat")]
    public MovementStyle gayaGerak = MovementStyle.Diam;
    public float moveSpeed = 10f;

    [Header("Pemicu Sensor")]
    [Tooltip("Jarak karakter (dalam meter) sebelum entitas ini mulai bergerak. \n(Saran: 80-100 meter)")]
    public float triggerDistance = 80f;

    private Transform playerTransform;
    private bool isActivated = false;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;
    }

    void Update()
    {
        if (playerTransform == null) return;

        if (!isActivated)
        {
            float distanceToPlayer = transform.position.z - playerTransform.position.z;

            if (distanceToPlayer <= triggerDistance && distanceToPlayer > -10f)
            {
                isActivated = true;
                TriggerAnimation();
            }
        }

        if (isActivated)
        {
            MoveBasedOnStyle();
        }
    }

    private void MoveBasedOnStyle()
    {
        Vector3 direction = Vector3.zero;

        switch (gayaGerak)
        {
            case MovementStyle.LariMenjauh: direction = Vector3.forward; break;
            case MovementStyle.SerudukMendekat: direction = Vector3.back; break;
            case MovementStyle.NyeberangKanan: direction = Vector3.right; break;
            case MovementStyle.NyeberangKiri: direction = Vector3.left; break;
            
            case MovementStyle.TerbangMelintas: direction = (Vector3.back + Vector3.down * 0.1f); break; 
        }

        transform.Translate(direction * moveSpeed * Time.deltaTime, Space.World);

        if (direction != Vector3.zero && gayaGerak != MovementStyle.TerbangMelintas && gayaGerak != MovementStyle.LariMenjauh)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
        }
    }

    private void TriggerAnimation()
    {
        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null)
        {
            anim.SetFloat("YVelocity", 0f); 
            anim.SetBool("IsGrounded", true);
        }
    }
}