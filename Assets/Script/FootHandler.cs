using UnityEngine;

public class FootstepHandler : MonoBehaviour
{
    public AudioClip[] footstepClips;   // Mảng chứa nhiều clip bước chân
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    public void OnFootstep()
    {
        // Đảm bảo AudioSource được khởi tạo
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        // Kiểm tra footstepClips
        if (footstepClips == null || footstepClips.Length == 0)
        {
            Debug.LogWarning("Footstep clips not assigned!");
            return;
        }

        int index = Random.Range(0, footstepClips.Length);
        if (footstepClips[index] != null)
        {
            audioSource.PlayOneShot(footstepClips[index]);
        }
    }
}
