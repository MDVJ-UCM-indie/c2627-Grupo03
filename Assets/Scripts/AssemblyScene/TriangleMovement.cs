using UnityEngine;

public class TriangleMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float height = 0.05f;

    void Update() 
    {
        float newY = Mathf.Sin(Time.time * speed);
        transform.position = new Vector3(transform.position.x, transform.position.y +(newY * height), transform.position.z);
    }
}
