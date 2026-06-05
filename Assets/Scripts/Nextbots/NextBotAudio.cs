using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(AudioSource))]
public class NextBotAudio : NetworkBehaviour
{
    [Header("Audio Sources")]
    public AudioSource targetAudio;   // loop 3D
    public AudioSource screamerAudio; // one-shot 3D

    [Header("Hearing Distances")]
    public float minHearDistance = 2f;
    public float maxHearDistance = 30f;

    private void Start()
    {
        // Configurar audio 3D y Mixer
        if (targetAudio != null)
        {
            Setup3DAudio(targetAudio);

            // 🔹 Iniciar loop automáticamente si tiene clip
            if (targetAudio.clip != null && !targetAudio.isPlaying)
                targetAudio.Play();
        }

        if (screamerAudio != null)
        {
            Setup3DAudio(screamerAudio);
        }
    }

    private void Setup3DAudio(AudioSource source)
    {
        // 3D y spatial
        source.spatialBlend = 1f;
        source.minDistance = minHearDistance;
        source.maxDistance = maxHearDistance;
        source.rolloffMode = AudioRolloffMode.Linear;

        // MixerGroup SFX del GameSettings
        if (GameSettings.Instance != null && GameSettings.Instance.mixer != null)
        {
            var sfxGroup = GameSettings.Instance.mixer.FindMatchingGroups("Music");
            if (sfxGroup.Length > 0)
                source.outputAudioMixerGroup = sfxGroup[0];
        }
    }

    private void Update()
    {
        if (!IsClient || targetAudio == null || !targetAudio.isPlaying) return;

        float closestDistance = float.MaxValue;
        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            if (client.PlayerObject == null) continue;
            float d = Vector3.Distance(transform.position, client.PlayerObject.transform.position);
            if (d < closestDistance) closestDistance = d;
        }

        targetAudio.volume = Mathf.Clamp01(CalculateVolume(closestDistance));
    }

    private float CalculateVolume(float distance)
    {
        if (distance <= minHearDistance) return 1f;
        if (distance >= maxHearDistance) return 0f;
        float t = 1f - ((distance - minHearDistance) / (maxHearDistance - minHearDistance));
        return t * t;
    }

    #region Target Audio Loop
    public void PlayTargetAudio()
    {
        if (targetAudio == null || targetAudio.isPlaying) return;
        targetAudio.Play();
    }

    public void StopTargetAudio()
    {
        if (targetAudio == null) return;
        targetAudio.Stop();
    }
    #endregion

    #region Screamer Audio
    // 🔹 Este método se llama directamente cuando toca
    public void PlayScreamer()
    {
        if (screamerAudio == null || screamerAudio.clip == null) return;

        // Configurar 3D y Mixer por si acaso
        Setup3DAudio(screamerAudio);

        screamerAudio.PlayOneShot(screamerAudio.clip);
    }
    #endregion
}
