using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;   // Singleton
    public GameObject gameOverPanel;      // Painel arrastado pelo Inspector

    public int zombiesPassed = 0;         // Quantos zumbis já passaram

    void Awake()
    {
        // Configura o Singleton
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void ZumbiPassou()
    {
        zombiesPassed++;
        Debug.Log("Zumbi passou! Total = " + zombiesPassed);

        if (zombiesPassed >= 3)
        {
            GameOver();
        }
    }

    public void GameOver()
    {
        Debug.Log("GAME OVER!");
        Time.timeScale = 0f;              // Pausa o jogo
        gameOverPanel.SetActive(true);    // Mostra a tela de Game Over
    }

    public void VoltarMenu()
    {
        Time.timeScale = 1f;              // Despausa o jogo
        SceneManager.LoadScene("Menu");   // Carrega a cena do menu
    }
}
