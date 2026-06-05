using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class JumpscareManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject jumpscarePanel;    // Panel completo (fondo oscuro + imagen)
    public Image jumpscareImage;         // Imagen del NextBot dentro del panel
    public float displayDuration = 2f;   // Tiempo que dura el jumpscare
    public Animator screenAnimator;      // Animator de la imagen o panel

    private Coroutine currentRoutine;

    void Awake()
    {
        // Al principio, todo desactivado
        if (jumpscarePanel != null)
            jumpscarePanel.SetActive(false);
    }

    public void PlayJumpscare(Sprite botSprite)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(JumpscareRoutine(botSprite));
    }

    public void StopJumpscare()
    {
        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);
            currentRoutine = null;
        }

        if (jumpscarePanel != null)
            jumpscarePanel.SetActive(false);
    }

    private IEnumerator JumpscareRoutine(Sprite botSprite)
    {
        if (jumpscarePanel == null || jumpscareImage == null)
            yield break;

        // Poner el sprite y activar el panel
        jumpscareImage.sprite = botSprite;
        jumpscarePanel.SetActive(true);

        // Lanzar animación si existe
        if (screenAnimator != null)
            screenAnimator.SetTrigger("Jumpscare");

        // Esperar la duración del jumpscare
        yield return new WaitForSeconds(displayDuration);

        // Desactivar todo al terminar
        jumpscarePanel.SetActive(false);
        currentRoutine = null;
    }
}
