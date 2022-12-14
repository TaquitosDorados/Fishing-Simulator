using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheepCheep : MonoBehaviour
{
    public BoxCollider2D Boca;
    public BoxCollider2D Cuerpo;

    private GameManager game;
    private bool atrapado;
    private bool onArea;
    // Start is called before the first frame update
    void Start()
    {
        game = FindObjectOfType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && onArea)
        {
            game.puntaje++;
            game.picado = false;
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Gusano" && !game.picado)
        {
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, -90));
            transform.position = new Vector2(collision.transform.position.x + 0.25f, collision.transform.position.y -0.5f);
            transform.parent = collision.transform;

            Boca.enabled = false;
            Cuerpo.enabled = true;

            game.picado = true;

            GetComponent<ObjectMovement>().enabled = false;

            atrapado = true;
        }

        if(collision.tag == "Hazard" && game.picado && atrapado)
        {
            transform.parent = null;
            GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            game.picado = false;

            Boca.enabled = false;
            Cuerpo.enabled = false;
        }

        if(collision.tag == "Killer")
        {
            Destroy(gameObject);
        }

        if (collision.tag == "Click")
        {
            onArea = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.tag == "Click")
        {
            onArea = false;
        }
    }
}
