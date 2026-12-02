using UnityEngine;

public class IsometricCameraController : MonoBehaviour
{
    [SerializeField] private float panSpeed = 14f;
    [SerializeField] private Vector2 xBounds = new Vector2(-20f, 20f);
    [SerializeField] private Vector2 zBounds = new Vector2(-20f, 20f);

    private void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = transform.right;
        right.y = 0f;
        right.Normalize();

        Vector3 move = (right * h + forward * v) * (panSpeed * Time.deltaTime);
        Vector3 nextPos = transform.position + move;

        nextPos.x = Mathf.Clamp(nextPos.x, xBounds.x, xBounds.y);
        nextPos.z = Mathf.Clamp(nextPos.z, zBounds.x, zBounds.y);

        transform.position = nextPos;
    }
}
