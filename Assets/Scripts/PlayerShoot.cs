using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [Header("Sparo")]
    public float damage = 25f;
    public float range = 100f;
    public float impactForce = 50f;

    [Header("Delay tra colpi")]
    public float shootDelay = 0.5f;

    private float nextTimeToShoot = 0f;

    public Camera fpsCam;

    [Header("Hit Effect")]
    public GameObject hitEffect;

    void Update()
    {
        if (Input.GetButton("Fire1") && Time.time >= nextTimeToShoot)
        {
            nextTimeToShoot = Time.time + shootDelay;
            Shoot();
        }
    }

    void Shoot()
    {
        RaycastHit hit;

        Debug.DrawRay(fpsCam.transform.position, fpsCam.transform.forward * range, Color.red, 1f);

        if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range))
        {
            Debug.Log("Colpito: " + hit.transform.name);

          
            EnemyController enemy = hit.transform.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            
            Rigidbody rb = hit.rigidbody;
            if (rb != null)
            {
                rb.AddForce(-hit.normal * impactForce, ForceMode.Impulse);
            }

            
            if (hitEffect != null)
            {
                GameObject impact;

                if (enemy != null)
                {
                    impact = Instantiate(hitEffect, hit.point, Quaternion.LookRotation(hit.normal), hit.transform);
                }
                else
                {
                    impact = Instantiate(hitEffect, hit.point, Quaternion.LookRotation(hit.normal));
                }

                Destroy(impact, 2f);
            }
        }
    }
}