using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] private Transform LookingAt;
    [SerializeField] private float pivotHeight = 1.6f;
    [SerializeField] private Vector3 offset = new Vector3(0.6f, 0.3f, -3f);
    [SerializeField] private float lookAheadDistance = 15f;
    [SerializeField] private float aimSideOffset = 0.5f;
    [SerializeField] private float collisionRadius = 0.3f;
    [SerializeField] private float returnSpeed = 3f;
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float minPitch = -30f;
    [SerializeField] private float maxPitch = 60f;
    private float maxDistance;
    private float currentDistance;
    private float yaw;
    private float pitch;
    private InputSystem_Actions input;
    private Vector2 lookInput;

    private void Awake() => input = new InputSystem_Actions();
    private void OnEnable() => input.Player.Enable();
    private void OnDisable() => input.Player.Disable();

    private void Start()
    {
        maxDistance = offset.magnitude;
        currentDistance = maxDistance;

        yaw = LookingAt.eulerAngles.y;
    }

    /// <summary>
    /// LateUpdate is called every frame, if the Behaviour is enabled.
    /// It is called after all Update functions have been called.
    /// </summary>
    private void LateUpdate()
    {
        lookInput = input.Player.Look.ReadValue<Vector2>();
        yaw += lookInput.x * mouseSensitivity;
        pitch -= lookInput.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);

        // Point the camera orbits around (roughly the player's head/shoulders)
        Vector3 pivot = LookingAt.position + Vector3.up * pivotHeight;

        // Ideal direction from the pivot to the camera, following the orbit rotation
        Vector3 direction = (orbitRotation * offset).normalized;

        if (Physics.SphereCast(pivot, collisionRadius, direction, out RaycastHit hit, maxDistance))
            currentDistance = hit.distance;
        else {currentDistance = Mathf.Lerp(currentDistance, maxDistance, returnSpeed * Time.deltaTime);}

        transform.position = pivot + direction * currentDistance;

        // right pivot
        Vector3 aimPoint = pivot + orbitRotation * Vector3.forward * lookAheadDistance + orbitRotation * Vector3.right * aimSideOffset;

        transform.rotation = Quaternion.LookRotation(aimPoint - transform.position);
    }
}