using System.Collections.Generic;
using UnityEngine;

public sealed class MenuActions : MonoBehaviour
{
    public Renderer targetRenderer;
    public GameObject spawnPrefab;
    public Transform spawnPoint;

    private readonly List<GameObject> spawned = new();
    private Material targetMaterial;
    private Color initialColor;

    public void ChangeColor()
    {
        if (targetMaterial == null)
        {
            targetMaterial = targetRenderer.material;
            initialColor = targetMaterial.color;
        }

        float hue = (Random.value + 0.5f) % 1f;
        targetMaterial.color = Color.HSVToRGB(hue, 0.75f, 0.95f);
        Debug.Log("Menu: changed target color.", this);
    }

    public void SpawnObject()
    {
        Vector3 offset = Vector3.right * (0.22f * (spawned.Count % 5)) +
                         Vector3.forward * (0.22f * (spawned.Count / 5));
        var prop = Instantiate(spawnPrefab, spawnPoint.position + offset, Quaternion.identity);
        spawned.Add(prop);
        Debug.Log("Menu: spawned object " + spawned.Count + ".", this);
    }

    public void ResetScene()
    {
        if (targetMaterial != null)
            targetMaterial.color = initialColor;

        foreach (var prop in spawned)
            Destroy(prop);

        spawned.Clear();
        Debug.Log("Menu: reset color and spawned objects.", this);
    }

    private void OnDestroy()
    {
        Destroy(targetMaterial);
    }
}
