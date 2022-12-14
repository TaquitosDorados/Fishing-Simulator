using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public GameObject ui;
    public Text puntaje;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(empezar());
    }


    IEnumerator empezar()
    {
        yield return new WaitForSeconds(9.5f);
        ui.SetActive(true);
        puntaje.text = "x " + PlayerPrefs.GetInt("puntuacion");
    }

    public void menu()
    {
        SceneManager.LoadScene("Menu");
    }
}
