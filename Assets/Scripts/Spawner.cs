using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public List<GameObject> Objects;
    public bool irDerecha;
    public GameObject tijera;
    public bool tijeraSpawner;

    private float timePassed;
    private float timer;
    // Start is called before the first frame update
    void Start()
    {
        timePassed = Time.time;
        timer = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time - timer>1)
        {
            if (!tijeraSpawner)
            {
                float rand = Random.Range(0f, 100f);
                rand -= (Time.time - timePassed) / 100;

                if (rand <= 1.0f)
                {
                    int i = Random.Range(0, Objects.Count);
                    var inst = Instantiate(Objects[i]);
                    inst.transform.position = transform.position;

                    if (irDerecha)
                    {
                        inst.GetComponent<ObjectMovement>().Derecha = true;
                    }
                }
            } else
            {
                if(Random.Range(0.0f,100.0f) <= 5)
                {
                    var inst = Instantiate(tijera);
                    inst.transform.position = transform.position;

                    if (irDerecha)
                    {
                        inst.GetComponent<ObjectMovement>().Derecha = true;
                    }
                }
            }


            timer = Time.time;
        }
    }
}
