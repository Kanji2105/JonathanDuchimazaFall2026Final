using UnityEngine;

public class KeyCollectible : MonoBehaviour, IInteractable
{
    private bool collected = false;

    public void Interact()
    {
        if (collected || GameManager.Instance == null)
            return;

        collected = true;
        GameManager.Instance.CollectKey();

        Destroy(gameObject);
    }
}