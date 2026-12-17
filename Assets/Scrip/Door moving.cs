
using UnityEngine;

public class Doormoving : MonoBehaviour, IInteractable
{
    [Header("Door Movement")]
    public float openAngle = 90f;
    public float openSpeed = 120f;

    [Header("Door Sounds")]
    public AudioClip openSound;
    public AudioClip closeSound;

    [Header("Audio Settings")]
    [Range(0f, 1f)]
    public float doorVolume = 1f;

    public float minDistance = 3f;
    public float maxDistance = 20f;

    private AudioSource doorAudio;
    private bool isopen = false;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        closedRotation = transform.localRotation;

        openRotation = closedRotation *
            Quaternion.Euler(0f, openAngle, 0f);

        doorAudio = GetComponent<AudioSource>();

        if (doorAudio == null)
            doorAudio = gameObject.AddComponent<AudioSource>();

        doorAudio.playOnAwake = false;
        doorAudio.loop = false;
        doorAudio.spatialBlend = 1f;
        doorAudio.volume = doorVolume;
        doorAudio.dopplerLevel = 0f;
        doorAudio.minDistance = minDistance;
        doorAudio.maxDistance = maxDistance;
        doorAudio.rolloffMode = AudioRolloffMode.Logarithmic;
    }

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
        if (Time.timeScale == 0f)
            return;

        isopen = !isopen;

        doorAudio.Stop();
        doorAudio.volume = doorVolume;

        if (isopen && openSound != null)
        {
            doorAudio.PlayOneShot(openSound);
        }
        else if (!isopen && closeSound != null)
        {
            doorAudio.PlayOneShot(closeSound);
        }
    }
}
