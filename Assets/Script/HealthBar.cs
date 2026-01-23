using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image healthBarImage;
    [SerializeField] private Canvas healthBarCanvas;
    [SerializeField] private Vector3 offsetPosition = new Vector3(0, 2, 0);
    
    private float maxHealth = 100f;
    private float currentHealth = 100f;
    private Transform cameraTransform;

    void Start()
    {
        // Tìm camera chính
        cameraTransform = Camera.main?.transform;

        // Nếu không có healthBarCanvas assign, tạo một
        if (healthBarCanvas == null)
        {
            CreateHealthBarUI();
        }

        // Nếu không có healthBarImage, tìm nó
        if (healthBarImage == null)
        {
            healthBarImage = GetComponentInChildren<Image>();
        }
    }

    void Update()
    {
        // Đảm bảo health bar luôn hướng về camera
        if (cameraTransform != null && healthBarCanvas != null)
        {
            healthBarCanvas.transform.LookAt(cameraTransform);
        }

        // Cập nhật vị trí health bar theo vị trí quái
        if (healthBarCanvas != null)
        {
            healthBarCanvas.transform.position = transform.position + offsetPosition;
        }
    }

    // Khởi tạo health bar
    public void Initialize(float max)
    {
        maxHealth = max;
        currentHealth = max;
        UpdateHealthBar(currentHealth, maxHealth);
    }

    // Cập nhật health bar
    public void UpdateHealthBar(float current, float max)
    {
        currentHealth = current;
        maxHealth = max;

        if (healthBarImage != null)
        {
            float fillAmount = currentHealth / maxHealth;
            healthBarImage.fillAmount = fillAmount;

            // Thay đổi màu dựa trên HP
            if (fillAmount > 0.5f)
                healthBarImage.color = Color.green;
            else if (fillAmount > 0.25f)
                healthBarImage.color = Color.yellow;
            else
                healthBarImage.color = Color.red;
        }
    }

    // Tạo UI Health Bar nếu không có sẵn
    private void CreateHealthBarUI()
    {
        // Tạo Canvas
        GameObject canvasObj = new GameObject("HealthBarCanvas");
        canvasObj.transform.SetParent(transform);
        canvasObj.transform.localPosition = Vector3.zero;

        healthBarCanvas = canvasObj.AddComponent<Canvas>();
        healthBarCanvas.renderMode = RenderMode.WorldSpace;

        RectTransform canvasRect = canvasObj.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(2, 0.3f);

        // Tạo Background
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(canvasObj.transform);
        bgObj.transform.localPosition = Vector3.zero;

        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.color = Color.black;

        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.sizeDelta = new Vector2(2, 0.3f);

        // Tạo Health Bar Fill
        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(canvasObj.transform);
        fillObj.transform.localPosition = new Vector3(-1, 0, 0);

        healthBarImage = fillObj.AddComponent<Image>();
        healthBarImage.color = Color.green;

        RectTransform fillRect = fillObj.GetComponent<RectTransform>();
        fillRect.sizeDelta = new Vector2(2, 0.3f);
        fillRect.offsetMin = new Vector2(0, fillRect.offsetMin.y);
    }

    // Lấy health hiện tại
    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    // Lấy max health
    public float GetMaxHealth()
    {
        return maxHealth;
    }
}
