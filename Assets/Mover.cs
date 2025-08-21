using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mover : MonoBehaviour

{
    public float velocidad = 5f;  // Velocidad de movimiento

    // Update is called once per frame
    void Update()
    {
        // Obtener entrada horizontal (A/D o flechas izquierda/derecha)
        float horizontal = Input.GetAxis("Horizontal");

        // Obtener entrada vertical (W/S o flechas arriba/abajo)
        float vertical = Input.GetAxis("Vertical");

        // Crear un vector de movimiento
        Vector3 movimiento = new Vector3(horizontal, 0f, vertical);

        // Mover el objeto
        transform.Translate(movimiento * velocidad * Time.deltaTime);
    }
}
