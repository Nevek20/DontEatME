using UnityEngine;

public class Zombie : MonoBehaviour
{
    public float speed = 2f;

    void Update()
    {
        // desce pra baixo
        transform.position += Vector3.down * speed * Time.deltaTime;

        // se passar do limite inferior (chegou no chão)
        if (transform.position.y < -5f) // ajuste conforme sua câmera
        {
            GameManager.Instance.ZumbiPassou();
            Destroy(gameObject);
        }
    }
}
