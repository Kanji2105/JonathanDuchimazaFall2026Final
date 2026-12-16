using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class MenuManager : MonoBehaviour {
    public List<MenuPage> menuPages = new List<MenuPage>(); // Storing all the menu pages
    public static MenuManager instance; // Containing manager
    public MenuPage mainMenu; // Reference to main menu
    public MenuPage optionsMenu; // Reference to options menu

    private void Awake() {
        instance = this; // Setting instance
    }

    public void OpenMenu(MenuPage openPage) {
        // Disabling all other menus first
        foreach(MenuPage page in menuPages) {
            page.gameObject.SetActive(false);
        }
        openPage.gameObject.SetActive(true); // Enabling the new menu
    }
}


