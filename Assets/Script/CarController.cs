using UnityEngine;

public class CarController : MonoBehaviour
{
    [SerializeField] private Renderer carRenderer;
    public Animator animator;

    private void Awake()
    {
        // Fallback to any renderer in children if one was not assigned in the inspector
        if (carRenderer == null)
        {
            carRenderer = GetComponentInChildren<Renderer>();
        }
    }

    public void OpenCarDoor()
    {
        animator.SetTrigger("OpenDoor");
    }

    public void ChangeColor()
    {
        if (carRenderer != null)
        {
            carRenderer.material.color = new Color(Random.value, Random.value, Random.value);
        }
        else
        {
            Debug.LogWarning("No renderer available to recolor the car.");
        }
    }
}
