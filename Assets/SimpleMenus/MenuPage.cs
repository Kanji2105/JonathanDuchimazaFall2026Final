using UnityEngine;
using System.Collections.Generic;

public class MenuPage : MonoBehaviour {
    public List<MenuOption> menuOptions = new List<MenuOption>(); // Holding list of options
    public int currentlyFocusing = 0; // Currently selected option from the list

    void Start() {
        GetCurrentlyFocusing().Highlight(); // Inital highlight
    }
    void Update() {
        if(Input.GetKeyDown(KeyCode.UpArrow)) { // Moving up an option
            GetCurrentlyFocusing().ResetHighlight(); // Resetting previous highlight
            if(currentlyFocusing > 0) { // Checking if we're moving within bounds
                currentlyFocusing -= 1; // Up the list, assuming the list is sorted top to bottom
            }
            GetCurrentlyFocusing().Highlight(); // Highlighing new option
        }
        if (Input.GetKeyDown(KeyCode.DownArrow)) { // Moving down an option
            GetCurrentlyFocusing().ResetHighlight(); // Resetting previous highlight
            if (currentlyFocusing < menuOptions.Count-1) { // Checking if we're moving within bounds
                currentlyFocusing += 1; // Down the list, assuming the list is sorted top to bottom
            }
            GetCurrentlyFocusing().Highlight(); // Highlighing new option
        }
        if (Input.GetKeyDown(KeyCode.Return)) { // Executing the currently selected option
            GetCurrentlyFocusing().ExecuteOption();
        }
    }
    public MenuOption GetCurrentlyFocusing() { // Getting the currently focused option from the list
        return menuOptions[currentlyFocusing];
    }
}


