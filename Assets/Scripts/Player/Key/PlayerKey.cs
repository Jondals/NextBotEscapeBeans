using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class PlayerKeys : NetworkBehaviour
{
    [Header("UI")]
    public GameObject pickupTextObject;
    public Image[] keyIcons; // máximo 4

    [Header("Raycast")]
    public float interactDistance = 3f;

    public NetworkList<int> KeyIds = new NetworkList<int>();

    private TextMeshPro pickupText;
    private Camera playerCamera;
    private InputAction interactAction;

    private const int MAX_KEYS = 4;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        playerCamera = GetComponentInChildren<Camera>();
        interactAction = InputSystem.actions.FindAction("Interact");
        interactAction?.Enable();

        if (pickupTextObject != null)
        {
            pickupText = pickupTextObject.GetComponent<TextMeshPro>();
            pickupTextObject.SetActive(false);
        }

        KeyIds.OnListChanged += OnKeysChanged;

        UpdateKeyIcons();
    }

    public override void OnNetworkDespawn()
    {
        KeyIds.OnListChanged -= OnKeysChanged;
        interactAction?.Disable();
    }

    private void OnKeysChanged(NetworkListEvent<int> changeEvent)
    {
        UpdateKeyIcons();
    }

    private void Update()
    {
        if (!Application.isPlaying || !IsOwner || !IsSpawned) return;
        if (playerCamera == null || interactAction == null) return;

        HandleRaycast();
    }

    private void HandleRaycast()
    {
        bool showText = false;
        string text = "";

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * interactDistance, Color.red);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            if (hit.collider.CompareTag("Key"))
            {
                KeyPickup key = hit.collider.GetComponent<KeyPickup>();
                if (key != null && KeyIds.Count < MAX_KEYS)
                {
                    showText = true;
                    text = "Press E to pickup key";
                    if (interactAction.WasPressedThisFrame())
                        key.PickupServerRpc(OwnerClientId);
                }
            }
            else if (hit.collider.CompareTag("Door"))
            {
                Door door = hit.collider.GetComponent<Door>();
                if (door != null)
                {
                    showText = true;
                    text = "Press E to open / close";
                    if (interactAction.WasPressedThisFrame())
                        door.TryToggleDoor(this);
                }
            }
        }

        if (pickupTextObject != null)
            pickupTextObject.SetActive(showText);

        if (pickupText != null && showText)
            pickupText.text = text;
    }

    // ================== LLAVES ==================
    public void ObtainKeyInternal(int keyId)
    {
        if (!IsServer) return;
        if (KeyIds.Count >= MAX_KEYS) return;
        if (!KeyIds.Contains(keyId))
            KeyIds.Add(keyId);
    }

    [Rpc(SendTo.Server)]
    public void ConsumeKeyServerRpc(int keyId)
    {
        if (!IsServer) return;
        if (KeyIds.Contains(keyId))
            KeyIds.Remove(keyId);
    }

    public bool HasKey(int keyId) => KeyIds.Contains(keyId);

    private void UpdateKeyIcons()
    {
        if (!IsOwner) return;

        for (int i = 0; i < keyIcons.Length; i++)
        {
            if (keyIcons[i] != null)
                keyIcons[i].enabled = i < KeyIds.Count;
        }
    }
}
