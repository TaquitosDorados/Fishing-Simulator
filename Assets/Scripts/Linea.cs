using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Linea : MonoBehaviour
{
    private Vector3 mousePosition;
    private LineRenderer lineRenderer;
    private EdgeCollider2D edge;
    public List<Vector2> puntos;
    private GameManager game;
    // Start is called before the first frame update
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        edge = GetComponent<EdgeCollider2D>();
        game = FindObjectOfType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        mousePosition = Input.mousePosition;
        mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);

        lineRenderer.SetPosition(0, transform.position);
        lineRenderer.SetPosition(1, new Vector2(transform.position.x, mousePosition.y));
        
        puntos.Clear();
        puntos.Add(new Vector2(0.0f,0.0f));
        puntos.Add(new Vector2(0, mousePosition.y - 5.0f));

        edge.points = puntos.ToArray();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Shock" && game.carnada)
        {
            GusanoHandler gusano = FindObjectOfType<GusanoHandler>();
            Destroy(gusano.gameObject);
            game.carnada = false;
            game.picado = false;
        }
    }
}
