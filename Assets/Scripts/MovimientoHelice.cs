using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoHelice : MonoBehaviour
{
    float rotationspeed = 1f;
    float rotationspeedtotal;

    public float numero;

    void Start()
    {
        rotationspeedtotal = rotationspeed;
    }

    void Update()
    {
        if (numero == 1)
        {
            rotationspeedtotal = rotationspeed;
        }
        else
        {
            rotationspeedtotal = 0f;
        }

        transform.Rotate(0, rotationspeedtotal, 0);
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.name == "Sensor")
        {
            rotationspeed += 1f;
        }
        if (col.gameObject.name == "Jugador")
        rotationspeed = 0f;
        Destroy(col.gameObject);
    }
}
