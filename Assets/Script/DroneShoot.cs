using UnityEngine;

public class DroneShoot : MonoBehaviour
{
    [Header("Shooting")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform firePoint;
    [SerializeField] float shootCooldown = 0.5f;

    [Header("Shooting Range")]
    [SerializeField] float shootingRange = 15f;

    private float nextShootTime;

    void Update()
    {
        if (Input.GetKey(KeyCode.Space) && Time.time >= nextShootTime)
        {
            Shoot();
            nextShootTime = Time.time + shootCooldown;
        }
    }

    void Shoot()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        GameObject nearestEnemy = null;
        float nearestDistance = shootingRange;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy == null)
            return;

        Vector3 direction = (nearestEnemy.transform.position - firePoint.position).normalized;

        Quaternion bulletRotation = Quaternion.LookRotation(direction);

        Instantiate(bulletPrefab, firePoint.position, bulletRotation);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, shootingRange);
    }
}