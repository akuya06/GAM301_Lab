using UnityEngine;

public class BallController : MonoBehaviour
{
    [SerializeField] private Renderer ballRenderer;
    public Animator animator;

    private void Awake()
    {
        // Fallback to any renderer in children if one was not assigned in the inspector
        if (ballRenderer == null)
        {
            ballRenderer = GetComponentInChildren<Renderer>();
        }
    }
    public void ChangeColor()
    {
        if (ballRenderer != null)
        {
            ballRenderer.material.color = new Color(Random.value, Random.value, Random.value);
        }
        else
        {
            Debug.LogWarning("No renderer available to recolor the ball.");
        }
    }
}
