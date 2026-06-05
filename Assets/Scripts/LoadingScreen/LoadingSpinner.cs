using UnityEngine;

public class LoadingSpinner : MonoBehaviour
{
    [Header("Velocidad de rotación")]
    public float rotationSpeed = 180f;

    void Update()
    {
        transform.Rotate(0f, 0f, -rotationSpeed * Time.deltaTime);
    }
}
