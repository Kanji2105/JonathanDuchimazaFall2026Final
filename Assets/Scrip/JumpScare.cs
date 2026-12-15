using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class JumpscareController : MonoBehaviour
{
    [Header("Jumpscare Animation")]
    public Image jumpscareImage;
    public Sprite[] frames;
    public float frameDuration = 0.1f;

    [Header("Jumpscare Audio")]
    public AudioSource audioSource;
    public AudioClip jumpscareSound;

    private bool hasPlayed = false;

    public void PlayJumpscare()
    {
        if (hasPlayed) return;

        hasPlayed = true;
        StartCoroutine(JumpscareSequence());
    }

    IEnumerator JumpscareSequence()
    {
        Time.timeScale = 0f;

        jumpscareImage.gameObject.SetActive(true);

        if (audioSource != null && jumpscareSound != null)
        {
            audioSource.PlayOneShot(jumpscareSound);
        }

        foreach (Sprite frame in frames)
        {
            jumpscareImage.sprite = frame;

            yield return new WaitForSecondsRealtime(
                frameDuration);
        }

       

        Debug.Log("YOU DIED");
    }
}