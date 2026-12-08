using UnityEngine;

public class CarEscape : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TryEscape();
        }
    }
}