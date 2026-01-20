using UnityEngine;

public class SignedAngleRotate : MonoBehaviour
{
    public Transform target;

    void Update()
    {
        if (target == null) return;

        Vector2 dir = target.position - transform.position;
        float angle = Vector2.SignedAngle(Vector2.up, dir);

        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}
