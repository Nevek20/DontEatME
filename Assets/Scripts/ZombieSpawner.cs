using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public static int zombiesPassed = 0;

    public GameObject zombiePrefab;
    public float spawnInterval = 2f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnZombie), 1f, spawnInterval);
        Debug.Log("TimeScale no começo: " + Time.timeScale);
    }

    void SpawnZombie()
    {
        float randomX = Random.Range(-8f, 8f);
        Vector3 spawnPos = new Vector3(randomX, transform.position.y, 0);

        Instantiate(zombiePrefab, spawnPos, Quaternion.identity);
    }

    void Update()
    {
        if (zombiesPassed >= 3)
        {
            Debug.Log("GAME OVER");

            var gm = UnityEngine.Object.FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                gm.GameOver();
                Time.timeScale = 0f;
            }
            else
            {
                Debug.LogError("GameManager não encontrado na cena!");
            }
        }
    }
}
