using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    private bool isGameOver = false;

    void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Được gọi khi quái hoàn thành quãng đường
    public void GameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;
        Debug.Log("=== GAME OVER ===");
        Time.timeScale = 0f; // Dừng game

        // Hiện UI Game Over (có thể thêm sau)
        // ShowGameOverUI();
    }

    // Reset game
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }
}
