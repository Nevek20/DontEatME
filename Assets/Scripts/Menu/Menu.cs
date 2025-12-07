using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void Jogar()
    {
        Time.timeScale = 1f;
        ScoreManager.ResetScore();
        SceneManager.LoadScene("projct"); // nome da cena do jogo
    }

    public void ComoJogar()
    {
        SceneManager.LoadScene("ComoJogar");
    }

    public void Creditos()
    {
        SceneManager.LoadScene("Creditos");
    }

    public void Sair()
    {
        Application.Quit();
        Debug.Log("Saindo...");
    }
}
