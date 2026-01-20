using UnityEngine;

public class TurretRotation : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 4f;
    public bool smoothRotate = true;

    void Update()
    {
        if (target == null) return;

        Vector3 direction = target.position - transform.position;
        Quaternion desiredRot = Quaternion.LookRotation(direction);

        if (smoothRotate)
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Time.deltaTime * smoothSpeed);
        else
            transform.rotation = desiredRot;
    }
}
