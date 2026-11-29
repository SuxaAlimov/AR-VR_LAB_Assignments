using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public sealed class AudioCue : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip cueClip;

    private void Awake()
    {
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
        audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
        audioSource.minDistance = 1f;
        audioSource.maxDistance = 15f;
    }

    public void PlayCue()
    {
        if (isActiveAndEnabled && cueClip != null)
            audioSource.PlayOneShot(cueClip);
    }
}
