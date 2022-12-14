using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GusanoHandler : MonoBehaviour
{
    private Vector3 mousePosition;
    // Start is called before the first frame update
    void Start()
    {
        mousePosition = Input.mousePosition;
        mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);
        transform.position = new Vector2(mousePosition.x, mousePosition.y);
    }

    // Update is called once per frame
    void Update()
    {
        mousePosition = Input.mousePosition;
        mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);

        transform.position = new Vector2(0.5f, mousePosition.y);

        if (transform.position.y >= 4.3f)
        {
            transform.position = new Vector2(0.5f, 4.3f);
        }
    }
}
