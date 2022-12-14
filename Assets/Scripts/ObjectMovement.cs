using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectMovement : MonoBehaviour
{
    public bool Derecha;
    public bool Tijera;


    private float rand;

    // Start is called before the first frame update
    void Start()
    {
        rand = Random.Range(1.5f, 3.0f);
    }

    // Update is called once per frame
    void Update()
    {
        if (Derecha)
        {
            transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);
            rand = rand * (-1);
            Derecha = false;
        }

        if (Tijera)
        {
            transform.Translate(Vector2.left * Time.deltaTime * -rand);
        }
        else
        {
            transform.Translate(Vector2.left * Time.deltaTime * rand);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Killer")
        {
            Destroy(gameObject);
        }
    }


}
