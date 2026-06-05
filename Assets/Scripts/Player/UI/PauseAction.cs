using UnityEngine;
using UnityEngine.InputSystem;

public class PauseAction : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject optionsMenu;

    private InputAction menuAction;
    private InputAction moveAction;
    private InputAction lookAction;

    private void Start()
    {
        menuAction = InputSystem.actions.FindAction("Menu");
        moveAction = InputSystem.actions.FindAction("Move");
        lookAction = InputSystem.actions.FindAction("Look");

        if (menuAction == null)
            Debug.LogError("No se encontró la acción 'Menu'.");

        menuAction.performed += TogglePause;
    }

    private void OnDestroy()
    {
        if (menuAction != null)
            menuAction.performed -= TogglePause;
    }

    private void TogglePause(InputAction.CallbackContext context)
    {
        if (optionsMenu == null) return;

        bool isOpen = optionsMenu.activeSelf;

        optionsMenu.SetActive(!isOpen);

        if (!isOpen)
        {
            moveAction?.Disable();
            lookAction?.Disable();

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            moveAction?.Enable();
            lookAction?.Enable();

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
