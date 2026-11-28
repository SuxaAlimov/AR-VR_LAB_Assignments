using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class GrabFeedback : MonoBehaviour
{
    public Color grabbedColor = Color.green;

    private Material instanceMaterial;
    private Color originalColor;
    private int grabCount;
    private int activeGrabs;

    private void Awake()
    {
        instanceMaterial = GetComponent<Renderer>().material;
        originalColor = instanceMaterial.color;
    }

    public void OnGrabbed()
    {
        if (activeGrabs++ == 0)
        {
            grabCount++;
            instanceMaterial.color = grabbedColor;
            Debug.Log(gameObject.name + " grabbed. Total: " + grabCount, this);
        }
    }

    public void OnReleased()
    {
        if (activeGrabs > 0 && --activeGrabs == 0)
        {
            instanceMaterial.color = originalColor;
        }
    }

    private void OnDestroy()
    {
        Destroy(instanceMaterial);
    }
}
