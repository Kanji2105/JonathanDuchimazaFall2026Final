using UnityEngine;

public class PageCollectible : MonoBehaviour, IInteractable
{
    private bool collected = false;

    public void Interact()
    {
        if (collected || GameManager.Instance == null)
            return;

        collected = true;

        GameManager.Instance.CollectPage();

        Destroy(gameObject);
    }
}