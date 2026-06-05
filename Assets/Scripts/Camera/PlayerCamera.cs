using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerCamera : NetworkBehaviour
{
    public Transform cameraTransform;

    public float maxVerticalAngle = 85f;
    public float smoothTime = 0.05f;

    [Header("Head Bob")]
    public float bobFrequency = 8f;
    public float bobAmplitude = 0.05f;

    [Header("Sway")]
    public float swayAmount = 2f;
    public float swaySmooth = 6f;

    float xRotation;
    Vector3 initialLocalPos;
    float bobTimer;

    InputAction lookAction;
    InputAction moveAction;

    Quaternion cameraOffset = Quaternion.Euler(0f, 180f, 0f);

    void Start()
    {
        Renderer rend = GetComponentInChildren<Renderer>();
        if (rend != null && GameSettings.Instance != null)
        {
            rend.material.color = GameSettings.Instance.PlayerColor;
        }

        if (cameraTransform.TryGetComponent(out Camera cam))
            cam.fieldOfView = GameSettings.Instance.FOV;
    }


    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            cameraTransform.gameObject.SetActive(false);
            enabled = false;
            return;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        lookAction = InputSystem.actions.FindAction("Look");
        moveAction = InputSystem.actions.FindAction("Move");

        initialLocalPos = cameraTransform.localPosition;

        cameraTransform.localRotation = cameraOffset;
    }

    void LateUpdate()
    {
        if (!IsOwner) return;

        float currentSensitivity = GameSettings.Instance != null ? GameSettings.Instance.Sensitivity : 2.3f;
        Vector2 look = lookAction.ReadValue<Vector2>() * currentSensitivity;

        // ROTACIÓN VERTICAL
        xRotation -= look.y;
        xRotation = Mathf.Clamp(xRotation, -maxVerticalAngle, maxVerticalAngle);
        cameraTransform.localRotation = cameraOffset * Quaternion.Euler(xRotation, 0f, 0f);

        // ROTACIÓN HORIZONTAL
        transform.Rotate(Vector3.up, look.x, Space.Self);

        //ApplyHeadBob();
        //ApplySway(look);

        // Actualiza FOV en tiempo real
        if (cameraTransform.TryGetComponent(out Camera cam) && GameSettings.Instance != null)
        {
            cam.fieldOfView = GameSettings.Instance.FOV;
        }
    }

    void ApplyHeadBob()
    {
        Vector2 move = moveAction.ReadValue<Vector2>();

        if (move.magnitude > 0.1f)
        {
            bobTimer += Time.deltaTime * bobFrequency;
            float bobOffset = Mathf.Sin(bobTimer) * bobAmplitude;
            cameraTransform.localPosition = initialLocalPos + Vector3.up * bobOffset;
        }
        else
        {
            bobTimer = 0f;
            cameraTransform.localPosition = Vector3.Lerp(
                cameraTransform.localPosition,
                initialLocalPos,
                Time.deltaTime * 8f
            );
        }
    }

    void ApplySway(Vector2 look)
    {
        float swayX = Mathf.Clamp(-look.x * swayAmount, -5f, 5f);
        float swayY = Mathf.Clamp(-look.y * swayAmount, -5f, 5f);

        Quaternion swayRot = Quaternion.Euler(swayY, swayX, 0f);
        cameraTransform.localRotation *= Quaternion.Slerp(
            Quaternion.identity,
            swayRot,
            Time.deltaTime * swaySmooth
        );
    }
}
