using UnityEngine;

public class Weapon_Controller : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform firePointRight;
    [SerializeField] float fireRate = 0.5f;
    float nextFireTime = 0f;

    [SerializeField] GameObject flashEffect;

    void Update()
    {
        if (Input.GetButton("Jump") && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }
    void Shoot()
    {
        flashEffect.SetActive(true);
        Invoke("DisableFlash", 0.2f);
        Instantiate(bulletPrefab, firePointRight.position, firePointRight.rotation);
    }

    void DisableFlash()
    {
        flashEffect.SetActive(false);
    }
}