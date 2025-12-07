using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;

    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Colidiu com: " + collision.tag);

        if (collision.CompareTag("Zombie"))
        {
            ScoreManager.AddPoint();
            Destroy(collision.gameObject); // mata o zumbi
            Destroy(gameObject); // destrói a bala
        }
    }
}
