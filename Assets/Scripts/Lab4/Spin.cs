using UnityEngine;

public class Spin : MonoBehaviour
{
    [Range(0f, 180f)]
    public float degreesPerSecond = 45f;
    public bool isSpinning = true;

    private void Start()
    {
        Debug.Log(gameObject.name + ": Spin script is running.", this);
    }

    private void Update()
    {
        if (isSpinning)
        {
            transform.Rotate(Vector3.up, degreesPerSecond * Time.deltaTime);
        }
    }
}
