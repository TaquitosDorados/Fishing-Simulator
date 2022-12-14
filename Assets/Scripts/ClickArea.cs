using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ClickArea : MonoBehaviour
{
    private GameManager game;
    private bool onArea;

    private void Start()
    {
        game = FindObjectOfType<GameManager>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && onArea)
        {
            game.DarGusano();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Mouse")
        {
            onArea = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.tag == "Mouse")
        {
            onArea = false;
        }
    }
}
