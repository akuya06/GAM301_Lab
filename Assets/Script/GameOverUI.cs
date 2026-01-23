using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Text gameOverText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button quitButton;

    private bool hasShownGameOver = false;

    void Start()
    {
        // Nếu không assign từ Inspector, tìm tự động
        if (gameOverPanel == null)
        {
            gameOverPanel = GameObject.Find("GameOverPanel");
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        // Gán sự kiện cho nút
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
    }

    void Update()
    {
        // Kiểm tra nếu game over và chưa hiển thị UI
        if (GameManager.Instance.IsGameOver() && !hasShownGameOver)
        {
            ShowGameOver();
        }
    }

    private void ShowGameOver()
    {
        hasShownGameOver = true;
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (gameOverText != null)
        {
            gameOverText.text = "GAME OVER!\nQuái đã đến đích!";
        }

        Debug.Log("Hiển thị Game Over UI");
    }

    private void RestartGame()
    {
        Time.timeScale = 1f; // Bật lại game
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void QuitGame()
    {
        Time.timeScale = 1f;
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
