using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class IntroductionController : MonoBehaviour
{
    public Image introductionImage;
    public Sprite[] frames;

    public AudioSource audioSource;
    public AudioClip introductionSound;

    public float totalDuration = 35f;

    private bool hasStarted = false;

    public void PlayIntroduction()
    {
        if (hasStarted) return;

        hasStarted = true;
        StartCoroutine(IntroductionSequence());
    }

    IEnumerator IntroductionSequence()
    {
        introductionImage.gameObject.SetActive(true);

        if (audioSource != null && introductionSound != null)
        {
            audioSource.PlayOneShot(introductionSound);
        }

        float frameDuration = totalDuration / frames.Length;

        foreach (Sprite frame in frames)
        {
            introductionImage.sprite = frame;

            yield return new WaitForSecondsRealtime(frameDuration);
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }
}