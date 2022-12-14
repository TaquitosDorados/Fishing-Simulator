using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public bool picado;
    public int puntaje = 0;
    public bool carnada;
    public int gusanos = 2;
    public GameObject gusanoObject;
    public Text gusanosTxt;
    public Text puntajeTxt;
    public GameObject menuPausa;

    private bool pausado;
    // Update is called once per frame
    void Update()
    {
        if(gusanos == 0 && !carnada)
        {
            SceneManager.LoadScene("GameOver");
            PlayerPrefs.SetInt("puntuacion", puntaje);
        }

        gusanosTxt.text = "" + gusanos;
        puntajeTxt.text = "x " + puntaje;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Pausar();
        }
    }

    public void DarGusano()
    {
        if(!carnada)
        {
            Instantiate(gusanoObject);
            gusanos--;
            carnada = true;
        }
    }

    private void Pausar()
    {
        if (pausado)
        {
            menuPausa.SetActive(false);
            Time.timeScale = 1;
        }
        else
        {
            menuPausa.SetActive(true);
            Time.timeScale = 0;
        }
        pausado = !pausado;
    }
}
