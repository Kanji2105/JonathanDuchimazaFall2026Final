using UnityEngine;

public class Doormoving : MonoBehaviour
{
    public float openAngle = 90f;
        public float openSpeed = 120f;

    private bool isopen = false;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        closedRotation = transform.localRotation;


        openRotation = closedRotation * 
            Quaternion.Euler(0f, openAngle, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        Quaternion targetRotation = isopen
            ? openRotation
            : closedRotation;
        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation,
            targetRotation,
            openSpeed * Time.deltaTime
            );
    }

    public void Interact()
    {
        isopen = !isopen;
    }

}
