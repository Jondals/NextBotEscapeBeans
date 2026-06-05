using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : NetworkBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 7f;
    public float acceleration = 12f;

    [Header("Sprint")]
    public float sprintCooldown = 5f;

    [Header("Jump & Gravity")]
    public float gravity = -22f;
    public float jumpForce = 6f;

    [Header("Health")]
    public float maxHealth = 100f;
    public float nextBotContactDamage = 20f;
    private float currentHealth;

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float staminaDrain = 25f;
    public float staminaRegen = 15f;
    private float currentStamina;

    [Header("Death")]
    public JumpscareManager jumpscareManager;
    public MonoBehaviour[] scriptsToDisable;

    private CharacterController controller;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction sprintAction;

    private Vector3 velocity;
    private float currentSpeed;
    private Transform cameraPivot;

    private float sprintCooldownTimer;
    private bool canSprint = true;
    private bool isSprinting;
    private bool isDead = false;

    private bool isBeingRevived = false;
    private float reviveTimer = 0f;
    private const float reviveDuration = 5f;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            controller.enabled = false;
            return;
        }

        currentHealth = maxHealth;
        currentStamina = maxStamina;
        cameraPivot = GetComponentInChildren<Camera>().transform;

        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        sprintAction = InputSystem.actions.FindAction("Sprint");
    }

    void Update()
    {
        if (!IsOwner || isDead) return;

        HandleSprintTimers();

        bool grounded = controller.isGrounded;
        if (grounded && velocity.y < 0f) velocity.y = -2f;

        Vector2 input = moveAction.ReadValue<Vector2>();

        if (sprintAction.IsPressed() && canSprint && input.y > 0.1f && currentStamina > 0f)
        {
            isSprinting = true;
            currentStamina -= staminaDrain * Time.deltaTime;
        }
        else
        {
            isSprinting = false;
            currentStamina += staminaRegen * Time.deltaTime;
        }

        currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);

        if (currentStamina <= 0f)
        {
            canSprint = false;
            sprintCooldownTimer = sprintCooldown;
        }

        float targetSpeed = isSprinting ? sprintSpeed : walkSpeed;
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, acceleration * Time.deltaTime);

        Vector3 forward = cameraPivot.forward;
        Vector3 right = cameraPivot.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        Vector3 move = forward * input.y + right * input.x;
        controller.Move(move * currentSpeed * Time.deltaTime);

        if (jumpAction.WasPressedThisFrame() && grounded) velocity.y = jumpForce;

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        HandleReviveInput();
    }

    void HandleSprintTimers()
    {
        if (!canSprint)
        {
            sprintCooldownTimer -= Time.deltaTime;
            if (sprintCooldownTimer <= 0f) canSprint = true;
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (!IsOwner || isDead) return;

        if (other.CompareTag("NextBot"))
        {
            TakeDamage(nextBotContactDamage * Time.deltaTime, other);
        }
    }

    void TakeDamage(float damage, Collider killer = null)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        if (currentHealth <= 0f && !isDead)
            Die(killer);
    }

    void Die(Collider killer = null)
    {
        isDead = true;
        foreach (var script in scriptsToDisable) script.enabled = false;

        moveAction.Disable();
        jumpAction.Disable();
        sprintAction.Disable();

        velocity = Vector3.zero;

        // Jumpscare dinámico según NextBot
        if (jumpscareManager != null)
        {
            Sprite botSprite = null;
            if (killer != null)
            {
                NextBot bot = killer.GetComponent<NextBot>();
                if (bot != null) botSprite = bot.jumpscareSprite;
            }
            jumpscareManager.PlayJumpscare(botSprite);
        }
    }

    [ServerRpc]
    public void KillInstantServerRpc()
    {
        currentHealth = 0f;
        DieClientRpc(OwnerClientId);
    }

    [ClientRpc]
    void DieClientRpc(ulong clientId)
    {
        if (NetworkManager.Singleton.LocalClientId != clientId) return;
        Die();
    }

    public float GetHealthNormalized() => currentHealth / maxHealth;
    public float GetStaminaNormalized() => currentStamina / maxStamina;

    #region Revive Logic

    void HandleReviveInput()
    {
        if (isDead && Keyboard.current.eKey.isPressed)
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, 2f);
            foreach (var hit in hits)
            {
                PlayerMovement pm = hit.GetComponent<PlayerMovement>();
                if (pm != null && pm.isDead && !isBeingRevived)
                {
                    StartCoroutine(ReviveCoroutine(pm));
                }
            }
        }
    }

    IEnumerator ReviveCoroutine(PlayerMovement pm)
    {
        isBeingRevived = true;
        reviveTimer = 0f;

        while (reviveTimer < reviveDuration)
        {
            if (!Keyboard.current.eKey.isPressed)
            {
                isBeingRevived = false;
                yield break;
            }

            reviveTimer += Time.deltaTime;
            yield return null;
        }

        pm.Revive();
        isBeingRevived = false;
    }

    public void Revive()
    {
        currentHealth = maxHealth;
        isDead = false;

        foreach (var script in scriptsToDisable) script.enabled = true;

        moveAction.Enable();
        jumpAction.Enable();
        sprintAction.Enable();

        if (jumpscareManager != null)
            jumpscareManager.StopJumpscare();
    }

    #endregion
}
