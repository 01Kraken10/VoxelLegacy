using UnityEngine;

public class SmoothCamera : MonoBehaviour
{
    public Transform LookPosition;
    public float speed;
    void LateUpdate()
    {
        Vector3 direction = LookPosition.position - transform.position;
        Quaternion rot = Quaternion.LookRotation(direction).normalized;
        float Fspeed = Quaternion.Angle(transform.rotation, rot);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, rot, speed * Fspeed * Time.deltaTime);
    }
}
