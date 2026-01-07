using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.InputSystem;

public class Pause : MonoBehaviour
{
    public static bool isPaused = false;
    public GameObject pauseMenuUI;
    public float waitTime = 3f;
    public TMP_Text waitText;


    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                StartCoroutine(WaitAndResume(waitTime));
            }
            else
            {
                PauseGame();
            }
        }
    }

    //Đợi 3 giây rồi mới tiếp tục
    IEnumerator WaitAndResume(float waitTime)
    {
        float remainingTime = waitTime;
        while (remainingTime > 0)
        {
            waitText.gameObject.SetActive(true);
            waitText.text = "Resuming in " + remainingTime.ToString("F1") + " seconds...";
            yield return new WaitForSecondsRealtime(0.1f);
            remainingTime -= 0.1f;
        }
        Resume();
    }
    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        waitText.text = "";
        Time.timeScale = 1f;
        isPaused = false;
    }

    void PauseGame()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }
}