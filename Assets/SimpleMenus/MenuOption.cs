using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public enum MenuOptionSelected { 
    Play,
    Options,
    Quit,
    MouseSensitivity,
    Volume,
    SettingsBack
}


public class MenuOption : MonoBehaviour {
    public MenuOptionSelected optionSelected; // Current option
    public void ExecuteOption() { // Execute the option that is assigned here
        switch (optionSelected) {
            case MenuOptionSelected.Play:
                FindFirstObjectByType<IntroductionController>().PlayIntroduction();
                MenuManager.instance.mainMenu.gameObject.SetActive(false);
                break;
            case MenuOptionSelected.Options:
                MenuManager.instance.OpenMenu(MenuManager.instance.optionsMenu); // Changing to options menu
                break;
            case MenuOptionSelected.Quit:
                Application.Quit(); // Quitting game
                break;
            case MenuOptionSelected.MouseSensitivity:
                Debug.Log("Mouse Sensitivity"); // Not implemented mouse sensitivity
                break;
            case MenuOptionSelected.Volume:
                Debug.Log("Volume Change"); // Not implemented volume change
                break;
            case MenuOptionSelected.SettingsBack:
                MenuManager.instance.OpenMenu(MenuManager.instance.mainMenu); // Changing to main menu
                break;
        }
    }

    public void Highlight() { // Showing Highlight
        GetComponent<TMP_Text>().color = Color.yellow;
    }
    public void ResetHighlight() { // Resetting back to normal color
        GetComponent<TMP_Text>().color = Color.white;
    }
}

