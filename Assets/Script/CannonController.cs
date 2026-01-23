using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class CannonController : MonoBehaviour
{
    [Header("Tank Move")]
    public float moveSpeed = 6f;      // Tốc độ tiến/lùi
    public float turnSpeed = 90f;     // Tốc độ quay thân (yaw)

    [Header("Turret Pitch")]
    public float turretPitchSpeed = 30f; // Tốc độ ngẩng/hạ nòng
    public Vector2 pitchClamp = new Vector2(-10f, 80f);
    public Transform turretPivot;         // Gán trục xoay nòng (thường là child)

    public GameObject muzzle; // Vị trí nòng súng

    private float _pitch;

    private void Start()
    {
        if (turretPivot != null)
        {
            _pitch = turretPivot.localEulerAngles.x;
            if (_pitch > 180f) _pitch -= 360f;
        }
    }

    private void Update()
    {
        HandleMove();
        HandleTurretPitch();
    }

    private void HandleMove()
    {
        if (Keyboard.current == null) return;

        float moveInput = 0f;
        if (Keyboard.current.wKey.isPressed) moveInput = 1f;
        else if (Keyboard.current.sKey.isPressed) moveInput = -1f;

        float turnInput = 0f;
        if (Keyboard.current.aKey.isPressed) turnInput = -1f;
        else if (Keyboard.current.dKey.isPressed) turnInput = 1f;

        // Tiến/lùi theo hướng thân xe
        transform.Translate(Vector3.forward * moveInput * moveSpeed * Time.deltaTime, Space.Self);

        // Quay thân xe quanh trục Y
        transform.Rotate(Vector3.up, turnInput * turnSpeed * Time.deltaTime, Space.Self);
    }

    private void HandleTurretPitch()
    {
        if (turretPivot == null || Keyboard.current == null) return;

        float verticalInput = 0f;
        if (Keyboard.current.upArrowKey.isPressed) verticalInput = 1f;
        else if (Keyboard.current.downArrowKey.isPressed) verticalInput = -1f;

        _pitch += verticalInput * turretPitchSpeed * Time.deltaTime;
        _pitch = Mathf.Clamp(_pitch, pitchClamp.x, pitchClamp.y);

        Vector3 euler = turretPivot.localEulerAngles;
        euler.x = _pitch;
        turretPivot.localEulerAngles = euler;
    }
}