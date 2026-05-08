using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    public int Jumpheight;
    public Transform JugadorTR;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space)){
            JugadorTR.position = new Vector3(JugadorTR.position.x, Jumpheight, JugadorTR.position.z);

        }
    }
}
