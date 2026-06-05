// PlayerFlashlightHandler.cs
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerFlashlightHandler : NetworkBehaviour
{
    [Header("Raycast")]
    public float interactDistance = 3f;
    public string flashlightTag = "Flashlight";

    [Header("UI")]
    public GameObject pickupText;

    [Header("Offset")]
    public Vector3 localPositionOffset = new Vector3(0.25f, -0.2f, 0.5f);
    public Vector3 localRotationOffset = new Vector3(-10f, 0f, 0f);

    private InputAction interactAction;
    private InputAction flashlightAction;

    private Camera cam;

    public FlashlightPickup ownedFlashlight;

    public override void OnNetworkSpawn()
    {
        cam = GetComponentInChildren<Camera>();

        if (IsOwner)
        {
            interactAction = InputSystem.actions.FindAction("Interact");
            flashlightAction = InputSystem.actions.FindAction("Flashlight");

            interactAction.Enable();
            flashlightAction.Enable();

            pickupText.SetActive(false);
        }
    }

    void Update()
    {
        if (IsOwner)
        {
            HandleRaycast();
            HandleFlashlightToggle();
            UpdateLocalFlashlightPosition();
        }
    }

    void HandleRaycast()
    {
        pickupText.SetActive(false);
        if (ownedFlashlight != null) return;

        Ray ray = new(cam.transform.position, cam.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            if (hit.collider.CompareTag(flashlightTag))
            {
                pickupText.SetActive(true);

                if (interactAction.WasPressedThisFrame())
                {
                    FlashlightPickup fl = hit.collider.GetComponent<FlashlightPickup>();
                    if (fl != null)
                    {
                        ownedFlashlight = fl;
                        fl.PickupServerRpc(OwnerClientId);

                        Debug.Log("[Player] Picked up flashlight");
                    }
                }
            }
        }
    }

    void HandleFlashlightToggle()
    {
        if (ownedFlashlight == null) return;

        if (flashlightAction.WasPressedThisFrame())
        {
            Debug.Log("[Player] Flashlight toggle pressed");
            ownedFlashlight.ToggleLightLocal();
        }
    }

    // Dentro de PlayerFlashlightHandler
    void UpdateLocalFlashlightPosition()
    {
        if (ownedFlashlight == null) return;

        // Solo el dueño mueve la linterna
        if (!ownedFlashlight.IsOwner) return;

        Vector3 targetPos = cam.transform.position
                            + cam.transform.right * localPositionOffset.x
                            + cam.transform.up * localPositionOffset.y
                            + cam.transform.forward * localPositionOffset.z;
        Quaternion targetRot = cam.transform.rotation * Quaternion.Euler(localRotationOffset);

        ownedFlashlight.transform.position = targetPos;
        ownedFlashlight.transform.rotation = targetRot;
    }

}
