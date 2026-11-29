using UnityEngine;

public sealed class ComfortVignette : MonoBehaviour
{
    public Transform trackedOrigin;
    public CanvasGroup vignetteGroup;
    public float speedThreshold = 0.05f;
    public float fadeSpeed = 4f;

    private Vector3 lastPosition;

    private void OnEnable()
    {
        if (trackedOrigin != null)
            lastPosition = trackedOrigin.position;
    }

    private void LateUpdate()
    {
        float deltaTime = Time.deltaTime;
        if (deltaTime <= 0f)
            return;

        Vector3 position = trackedOrigin.position;
        float speed = Vector3.Distance(position, lastPosition) / deltaTime;
        lastPosition = position;
        vignetteGroup.alpha = Mathf.MoveTowards(vignetteGroup.alpha,
            speed > speedThreshold ? 1f : 0f, fadeSpeed * deltaTime);
    }

    private void OnDisable()
    {
        if (vignetteGroup != null)
            vignetteGroup.alpha = 0f;
    }
}
