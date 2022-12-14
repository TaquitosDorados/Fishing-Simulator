using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    private bool tutorial;
    public GameObject tutorialMenu;
    public GameObject menuNormal;
    public void Jugar()
    {
        SceneManager.LoadScene("LeFish");
    }

    public void Tutorial()
    {
        if (tutorial)
        {
            tutorialMenu.SetActive(false);
            menuNormal.SetActive(true);
        } else
        {
            tutorialMenu.SetActive(true);
            menuNormal.SetActive(false);
        }

        tutorial = !tutorial;
    }
}
