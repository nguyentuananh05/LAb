using UnityEngine;

public class TurretGun : MonoBehaviour
{
    public Transform enemy;
    public float turnSpeed = 4f;

    void Update()
    {
        if (enemy == null) return;

        Vector3 dir = enemy.position - transform.position;
        Quaternion look = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * turnSpeed);
    }
}
