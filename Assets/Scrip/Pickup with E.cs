using UnityEngine;

public class PickupwithE : MonoBehaviour
{
    public float interactRange = 3f;
    public GameObject promptText;

  

    // Update is called once per frame
    void Update()
    {
       if(Time.timeScale ==0f)
       {
            SetPrompt(false);
            return;
       }
        Ray ray = new Ray(transform.position, transform.forward);

        IInteractable interactable = null;

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            interactable = hit.collider.GetComponentInParent<IInteractable>();
        }

        SetPrompt(interactable != null);

        if (interactable != null && Input.GetKeyDown(KeyCode.E))
        {
            interactable.Interact();
        }
        SetPrompt(interactable != null);

    }
    void SetPrompt(bool show)
    {
        if (promptText != null && promptText.activeSelf!= show)promptText.SetActive(show);
    }
}
