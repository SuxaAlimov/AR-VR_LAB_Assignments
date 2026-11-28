using UnityEngine;

[RequireComponent(typeof(Renderer))]
public sealed class InteractionFeedback : MonoBehaviour
{
    private Material material;
    private Color baseColor;
    private int hovers;
    private int selections;

    private void Awake()
    {
        material = GetComponent<Renderer>().material;
        baseColor = material.color;
    }

    public void OnHoverStart()
    {
        hovers++;
        RefreshColor();
    }

    public void OnHoverEnd()
    {
        hovers = Mathf.Max(0, hovers - 1);
        RefreshColor();
    }

    public void OnSelected()
    {
        selections++;
        RefreshColor();
        Debug.Log(gameObject.name + " was selected.", this);
    }

    public void OnDeselected()
    {
        selections = Mathf.Max(0, selections - 1);
        RefreshColor();
    }

    private void RefreshColor()
    {
        material.color = selections > 0 ? Color.cyan : hovers > 0 ? Color.yellow : baseColor;
    }

    private void OnDestroy()
    {
        Destroy(material);
    }
}
