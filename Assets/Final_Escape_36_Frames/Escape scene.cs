using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EscapeSequence : MonoBehaviour
{
    public Image escapeImage;
    public Sprite[] frames;

    public AudioSource audioSource;
    public AudioClip escapeSound;

    public float totalDuration = 20f;

    private bool hasStarted = false;

    public void PlayEscape()
    {
        if (hasStarted) return;

        hasStarted = true;
        StartCoroutine(EscapeAnimation());
    }

    IEnumerator EscapeAnimation()
    {
        Time.timeScale = 0f;
        AudioListener.pause = true;

        if (audioSource != null)
        {
            audioSource.ignoreListenerPause = true;
            audioSource.playOnAwake = true;

            if (escapeSound != null)
            {
                audioSource.clip = escapeSound;
            }

            audioSource.Play();
        }

        escapeImage.gameObject.SetActive(true);

        float frameDuration = totalDuration / frames.Length;

        foreach (Sprite frame in frames)
        {
            escapeImage.sprite = frame;
            yield return new WaitForSecondsRealtime(frameDuration);
        }
    }
}