using UnityEngine;
using UnityEngine.EventSystems;

public class IsometricCameraController : MonoBehaviour
{
    [Header("Movement & Bounds")]
    public float panSpeed = 18f;
    public Vector2 xBounds = new Vector2(-25f, 25f);
    public Vector2 zBounds = new Vector2(-25f, 25f);

    [Header("Zoom (Orthographic or Height)")]
    public Camera targetCamera;
    public float zoomSpeed = 12f;
    public float minOrthoSize = 7f;
    public float maxOrthoSize = 22f;

    [Header("Rotation")]
    public float rotateSpeed = 90f;
    public float yawAngle = 45f;
    public float pitchAngle = 42f;

    private Vector3 lastPointerScreenPos;
    private bool isDragging;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = GetComponent<Camera>();
            if (targetCamera == null)
            {
                targetCamera = Camera.main;
            }
        }

        ApplyIsometricRotation();
    }

    private void Update()
    {
        if (IsPointerOverUI())
        {
            isDragging = false;
            return;
        }

        HandleKeyboardPan();
        HandleMouseDragPan();
        HandleZoom();
        HandleRotation();
        ClampPosition();
    }

    public void ApplyIsometricRotation()
    {
        transform.rotation = Quaternion.Euler(pitchAngle, yawAngle, 0f);
    }

    private void HandleKeyboardPan()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        if (Mathf.Abs(h) < 0.01f && Mathf.Abs(v) < 0.01f)
            return;

        Vector3 forward = Quaternion.Euler(0f, yawAngle, 0f) * Vector3.forward;
        Vector3 right = Quaternion.Euler(0f, yawAngle, 0f) * Vector3.right;

        Vector3 move = (forward * v + right * h).normalized * panSpeed * Time.deltaTime;
        transform.position += move;
    }

    private void HandleMouseDragPan()
    {
        if (Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2))
        {
            isDragging = true;
            lastPointerScreenPos = Input.mousePosition;
        }
        else if (Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(2))
        {
            isDragging = false;
        }

        if (!isDragging) return;

        Vector3 delta = Input.mousePosition - lastPointerScreenPos;
        lastPointerScreenPos = Input.mousePosition;

        Vector3 right = Quaternion.Euler(0f, yawAngle, 0f) * Vector3.right;
        Vector3 forward = Quaternion.Euler(0f, yawAngle, 0f) * Vector3.forward;

        float scale = 0.035f * panSpeed * Time.deltaTime;
        transform.position -= (right * delta.x + forward * delta.y) * scale;
    }

    private void HandleZoom()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) > 0.01f && targetCamera != null)
        {
            if (targetCamera.orthographic)
            {
                targetCamera.orthographicSize = Mathf.Clamp(
                    targetCamera.orthographicSize - scroll * zoomSpeed * 0.25f,
                    minOrthoSize,
                    maxOrthoSize
                );
            }
            else
            {
                Vector3 pos = transform.position;
                pos.y = Mathf.Clamp(pos.y - scroll * zoomSpeed * 0.5f, minOrthoSize, maxOrthoSize);
                transform.position = pos;
            }
        }

        if (Input.touchCount == 2)
        {
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);

            Vector2 prevT0 = t0.position - t0.deltaPosition;
            Vector2 prevT1 = t1.position - t1.deltaPosition;

            float prevMag = (prevT0 - prevT1).magnitude;
            float currMag = (t0.position - t1.position).magnitude;
            float diff = currMag - prevMag;

            if (targetCamera != null && targetCamera.orthographic)
            {
                targetCamera.orthographicSize = Mathf.Clamp(
                    targetCamera.orthographicSize - diff * 0.02f,
                    minOrthoSize,
                    maxOrthoSize
                );
            }
        }
    }

    private void HandleRotation()
    {
        if (Input.GetKey(KeyCode.Q))
        {
            yawAngle -= rotateSpeed * Time.deltaTime;
            ApplyIsometricRotation();
        }
        else if (Input.GetKey(KeyCode.E))
        {
            yawAngle += rotateSpeed * Time.deltaTime;
            ApplyIsometricRotation();
        }
    }

    private void ClampPosition()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, xBounds.x, xBounds.y);
        pos.z = Mathf.Clamp(pos.z, zBounds.x, zBounds.y);
        transform.position = pos;
    }

    private bool IsPointerOverUI()
    {
        if (DIFINDERQuickControls.IsPointerOverControls(Input.mousePosition)) return true;
        for (int i = 0; i < Input.touchCount; i++)
        {
            if (DIFINDERQuickControls.IsPointerOverControls(Input.GetTouch(i).position))
                return true;
        }

        if (EventSystem.current == null) return false;
        if (EventSystem.current.IsPointerOverGameObject()) return true;

        for (int i = 0; i < Input.touchCount; i++)
        {
            if (EventSystem.current.IsPointerOverGameObject(Input.GetTouch(i).fingerId))
                return true;
        }

        return false;
    }
}
