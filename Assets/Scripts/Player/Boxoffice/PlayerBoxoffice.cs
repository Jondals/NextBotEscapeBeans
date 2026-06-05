using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerBoxoffice : NetworkBehaviour
{
    [Header("Detection")]
    public float interactDistance = 3f;
    public string boxofficeTag = "Boxoffice";

    [Header("UI")]
    public GameObject pickupTextObject;

    private TextMeshProUGUI pickupTextTMP;
    private UnityEngine.UI.Text pickupTextUI;
    private Boxoffice currentBoxoffice;

    private Camera cam;
    private InputAction interactAction;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        cam = GetComponentInChildren<Camera>();

        interactAction = InputSystem.actions.FindAction("Interact");
        interactAction?.Enable();

        if (pickupTextObject != null)
        {
            pickupTextTMP = pickupTextObject.GetComponent<TextMeshProUGUI>();
            pickupTextUI = pickupTextObject.GetComponent<UnityEngine.UI.Text>();
            pickupTextObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (!IsOwner) return;

        DetectBoxoffice();

        if (currentBoxoffice != null)
        {
            if (pickupTextObject != null)
            {
                pickupTextObject.SetActive(true);
                if (pickupTextTMP != null)
                    pickupTextTMP.text = "Press E to open/close";
                else if (pickupTextUI != null)
                    pickupTextUI.text = "Press E to open/close";
            }

            if (interactAction != null && interactAction.WasPressedThisFrame())
            {
                currentBoxoffice.TryToggle();
            }
        }
        else if (pickupTextObject != null)
        {
            pickupTextObject.SetActive(false);
        }
    }

    private void DetectBoxoffice()
    {
        currentBoxoffice = null;

        if (cam == null) return;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * interactDistance, Color.cyan);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            if (hit.collider.CompareTag(boxofficeTag))
            {
                currentBoxoffice = hit.collider.GetComponentInParent<Boxoffice>();
            }
        }
    }
}
