using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.InputSystem;

public class Fade : MonoBehaviour
{
    private Renderer objectRenderer;
    private float fadeDuration = 5f;
    private Material[] materials;

    private void Start()
    {
        // Lấy Renderer component (cho 3D objects)
        objectRenderer = GetComponent<Renderer>();
        if (objectRenderer == null)
        {
            Debug.LogError("Không tìm thấy Renderer component!");
            return;
        }
        
        // Tạo material instances
        materials = objectRenderer.materials;
        
        // Bật transparent mode cho tất cả materials
        foreach (Material mat in materials)
        {
            // Thử set cho cả Standard và URP shader
            if (mat.HasProperty("_Surface"))
            {
                // URP/Lit shader
                mat.SetFloat("_Surface", 1); // 0 = Opaque, 1 = Transparent
                mat.SetFloat("_Blend", 0); // 0 = Alpha
            }
            
            // Standard shader
            if (mat.HasProperty("_Mode"))
            {
                mat.SetFloat("_Mode", 3); // 3 = Transparent
            }
            
            // Set blend mode
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            
            Debug.Log($"Material: {mat.name}, Shader: {mat.shader.name}");
        }
    }

    private void Update()
    {
        // Kiểm tra nếu bấm Space
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            StartCoroutine(FadeOut());
        }
    }

    private IEnumerator FadeOut()
    {
        float elapsedTime = 0f;
        float startAlpha = materials[0].color.a;
        
        Debug.Log($"Bắt đầu fade từ alpha = {startAlpha}");
        
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            
            // Tính toán alpha: từ startAlpha đến 0 trong fadeDuration giây
            float progress = elapsedTime / fadeDuration;
            float alpha = Mathf.Lerp(startAlpha, 0f, progress);
            
            // Áp dụng alpha cho tất cả materials
            foreach (Material mat in materials)
            {
                Color color = mat.color;
                color.a = alpha;
                mat.color = color;
                
                // Thử set cả BaseColor cho URP
                if (mat.HasProperty("_BaseColor"))
                {
                    mat.SetColor("_BaseColor", color);
                }
            }
            
            yield return null;
        }
        
        // Đảm bảo alpha = 0 khi kết thúc
        foreach (Material mat in materials)
        {
            Color color = mat.color;
            color.a = 0f;
            mat.color = color;
            
            if (mat.HasProperty("_BaseColor"))
            {
                mat.SetColor("_BaseColor", color);
            }
        }
        
        Debug.Log("Fade hoàn tất!");
    }
}
