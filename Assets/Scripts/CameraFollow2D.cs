using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public float smooth = 7f;
    public Vector3 offset = new Vector3(0, 1.5f, -10);

    void LateUpdate()
    {
        if (!target) return;

        Vector3 desired = target.position + offset;
        desired.z = -10f;

        transform.position = Vector3.Lerp(
            transform.position,
            desired,
            smooth * Time.deltaTime
        );
    }
}
