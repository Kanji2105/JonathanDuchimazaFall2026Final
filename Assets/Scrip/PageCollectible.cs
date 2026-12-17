
using UnityEngine;

public class PageCollectible : MonoBehaviour, IInteractable
{
    [Header("Pickup Audio")]
    public AudioClip pickupSound;

    [Range(0f, 1f)]
    public float pickupVolume = 1f;

    private bool collected = false;

    public void Interact()
    {
        if (collected || GameManager.Instance == null)
            return;

        collected = true;

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(
                pickupSound,
                transform.position,
                pickupVolume
            );
        }

        GameManager.Instance.CollectPage();

        Destroy(gameObject);
    }
}
