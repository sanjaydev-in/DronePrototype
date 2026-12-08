using UnityEngine;

public class DroneBullet : MonoBehaviour
{
    [SerializeField] float bulletSpeed = 30f;
    [SerializeField] int damage = 10;
    [SerializeField] float destroyTime = 3f;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.linearVelocity = transform.forward * bulletSpeed;

        Destroy(gameObject, destroyTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth health = other.GetComponent<EnemyHealth>();

            if (health != null)
            {
                health.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}