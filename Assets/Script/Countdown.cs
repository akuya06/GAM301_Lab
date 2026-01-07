using UnityEngine;
using TMPro;
using System.Collections;

public class Countdown : MonoBehaviour
{
    public TextMeshProUGUI countdownTextUI;
    public float countdownTime = 3.0f;
    private float currentTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(CountdownCoroutine());
    }
    IEnumerator CountdownCoroutine()
    {
        currentTime = countdownTime;
        while (currentTime > 0)
        {
            countdownTextUI.text = Mathf.Ceil(currentTime).ToString();
            yield return new WaitForSeconds(1.0f);
            currentTime -= 1.0f;
        }
        countdownTextUI.text = "Go!";
        yield return new WaitForSeconds(1.0f);
        countdownTextUI.gameObject.SetActive(false);
    }
}
