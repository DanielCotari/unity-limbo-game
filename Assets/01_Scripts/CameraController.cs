using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform objective;
    public float velocityCamera = 0.025f;
    public Vector3 displacement;

    private void LateUpdate()
    {
        Vector3 positionWant = objective.position + displacement;
        Vector3 positionSoftened = Vector3.Lerp(transform.position, positionWant, velocityCamera);
        transform.position = positionSoftened;
    }
}
