using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject mainMenu;
    public GameObject optionMenu;
    public Scene primerNivel;

    public void Awake()
    {
        OpenMainMenu();
    }

    public void OpenOptionPanel()
    {
        mainMenu.SetActive(false);
        optionMenu.SetActive(true);
    }

    public void OpenMainMenu()
    {
        optionMenu.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("EscenaPrueba");
    }
}
