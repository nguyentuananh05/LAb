using UnityEngine;

public class TurretShoot : MonoBehaviour
{
    public PlayerHealth player;
    public float fireRate = 1f;
    float nextFire = 0f;

    void Update()
    {
        if (Time.time > nextFire)
        {
            nextFire = Time.time + fireRate;
            player.TakeDamage(10);
        }
    }

    private void OnDrawGizmos()
    {
        if (player == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, player.transform.position);
    }
}
