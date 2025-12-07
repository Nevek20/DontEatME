using UnityEngine;

public class FogMovement : MonoBehaviour
{
    public float speed = 0.1f;
    public float resetPoint = -20f; 
    public float startPoint = 0f;

    void Update()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;

        if (transform.position.x >= startPoint)
        {
            transform.position = new Vector3(resetPoint, transform.position.y, transform.position.z);
        }
    }
}
