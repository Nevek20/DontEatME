using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();   
    }

    void Update()
    {
        float move = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);

        // Virar o sprite para o lado certo
        //if (move > 0)
            //transform.localScale = new Vector3(1, 1, 1);
        //else if (move < 0)
            //transform.localScale = new Vector3(-1, 1, 1);
    }
    void LateUpdate()
    {
        ClampToScreen();
    }

    void ClampToScreen()
    {
        // Pega limites da câmera em coordenadas de mundo
        Vector3 min = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 max = Camera.main.ViewportToWorldPoint(new Vector3(1, 1, 0));

        Vector3 pos = transform.position;

        // Limita apenas no eixo X (já que o player só anda pra esquerda/direita)
        pos.x = Mathf.Clamp(pos.x, min.x + 0.5f, max.x - 0.5f);

        transform.position = pos;
    }
}
