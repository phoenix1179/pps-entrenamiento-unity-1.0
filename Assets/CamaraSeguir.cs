using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamaraSeguir : MonoBehaviour
{
    public Transform jugador;      // El objeto jugador que seguirá la cámara
    public Vector3 offset;         // La distancia y altura de la cámara respecto al jugador

    void LateUpdate()
    {
        if (jugador != null)
        {
            transform.position = jugador.position + offset;
            transform.LookAt(jugador);
        }
    }
}

