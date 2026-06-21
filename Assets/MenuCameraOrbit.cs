using UnityEngine;
using UnityEngine.InputSystem;

public class MenuCameraOrbit : MonoBehaviour
{
    [SerializeField] private Vector3 pivotPoint = new(0f, 0f, 10f);
    [SerializeField] private float rotationSpeed = 0.12f;
    [SerializeField] private float zoomSpeed = 10f;
    [SerializeField] private float minDistance = 6f;
    [SerializeField] private float maxDistance = 18f;
    [SerializeField] private float minPitch = -25f;
    [SerializeField] private float maxPitch = 25f;
    [SerializeField] private float smoothSpeed = 6f;
    [SerializeField] private bool requireRightMouseButton = true;

    private Vector3 _baseOffset;
    private float _targetDistance;
    private float _currentDistance;
    private float _targetYaw;
    private float _targetPitch;
    private float _currentYaw;
    private float _currentPitch;

    private void Awake()
    {
        _baseOffset = transform.position - pivotPoint;
        _targetDistance = Mathf.Clamp(_baseOffset.magnitude, minDistance, maxDistance);
        _currentDistance = _targetDistance;

        Vector3 initialDirection = (_baseOffset.sqrMagnitude > 0f ? _baseOffset : Vector3.back).normalized;
        Vector3 initialEuler = Quaternion.LookRotation(initialDirection, Vector3.up).eulerAngles;

        _targetYaw = NormalizeAngle(initialEuler.y);
        _targetPitch = NormalizeAngle(initialEuler.x);
        _currentYaw = _targetYaw;
        _currentPitch = _targetPitch;
    }

    private void LateUpdate()
    {
        if (Mouse.current == null || !Application.isFocused)
        {
            return;
        }

        bool canRotate = !requireRightMouseButton || Mouse.current.rightButton.isPressed;
        Cursor.lockState = canRotate ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !canRotate;

        Vector2 scrollDelta = Mouse.current.scroll.ReadValue();
        if (Mathf.Abs(scrollDelta.y) > Mathf.Epsilon)
        {
            _targetDistance = Mathf.Clamp(_targetDistance - scrollDelta.y * zoomSpeed, minDistance, maxDistance);
        }

        if (canRotate)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            _targetYaw += mouseDelta.x * rotationSpeed;
            _targetPitch = Mathf.Clamp(_targetPitch - mouseDelta.y * rotationSpeed, minPitch, maxPitch);
        }

        float blend = 1f - Mathf.Exp(-smoothSpeed * Time.unscaledDeltaTime);
        _currentYaw = Mathf.Lerp(_currentYaw, _targetYaw, blend);
        _currentPitch = Mathf.Lerp(_currentPitch, _targetPitch, blend);
        _currentDistance = Mathf.Lerp(_currentDistance, _targetDistance, blend);

        Quaternion orbitRotation = Quaternion.Euler(_currentPitch, _currentYaw, 0f);
        Vector3 orbitOffset = orbitRotation * Vector3.back * _currentDistance;
        Vector3 desiredPosition = pivotPoint + orbitOffset;

        transform.position = desiredPosition;
        transform.rotation = Quaternion.LookRotation(pivotPoint - desiredPosition, Vector3.up);
    }

    private static float NormalizeAngle(float angle)
    {
        if (angle > 180f)
        {
            angle -= 360f;
        }

        return angle;
    }
}
