using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int totalPages = 8;
    public int collectedPages = 0;
    public bool hasCarKey = false;

    public TMP_Text pageCounter;
    public TMP_Text objectiveText;

    public EscapeSequence escapeSequence;

    void Awake()
    {
        Instance = this;

        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    void Start()
    {
        collectedPages = 0;
        hasCarKey = false;
        UpdateUI();
    }

    public void CollectPage()
    {
        if (collectedPages >= totalPages)
            return;

        collectedPages++;
        UpdateUI();
    }

    public void CollectKey()
    {
        hasCarKey = true;
        UpdateUI();
    }

    public void TryEscape()
    {
        if (collectedPages < totalPages)
        {
            Debug.Log("Collect all the pages first!");
            return;
        }

        if (!hasCarKey)
        {
            Debug.Log("Find the car key!");
            return;
        }

        WinGame();
    }

    void UpdateUI()
    {
        if (pageCounter != null)
        {
            pageCounter.text = "Pages: " +
                collectedPages + "/" + totalPages;
        }

        if (objectiveText != null)
        {
            if (collectedPages < totalPages)
                objectiveText.text = "Collect all 8 pages";
            else if (!hasCarKey)
                objectiveText.text = "Find the car key";
            else
                objectiveText.text = "Return to the car";
        }
    }

    void WinGame()
    {
        Debug.Log("You escaped!");

        if (objectiveText != null)
            objectiveText.text = "You escaped!";

        if (escapeSequence != null)
        {
            escapeSequence.PlayEscape();
        }
    }
}