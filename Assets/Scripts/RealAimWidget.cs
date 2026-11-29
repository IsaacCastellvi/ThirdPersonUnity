using UnityEngine;

public class RealAimWidget : MonoBehaviour
{
    [SerializeField] private RectTransform img;
    [SerializeField] private RaycastLookAt raycastLookAt;
    private Camera cam;

    private void Awake() => cam = Camera.main;

    /// <summary>
    /// LateUpdate is called every frame, if the Behaviour is enabled.
    /// It is called after all Update functions have been called.
    /// </summary>
    private void LateUpdate()
    {
        Vector3 screenPos = cam.WorldToScreenPoint(raycastLookAt.lookingAt);
        img.gameObject.SetActive(screenPos.z > 0f);
        img.position = screenPos;
    }
}