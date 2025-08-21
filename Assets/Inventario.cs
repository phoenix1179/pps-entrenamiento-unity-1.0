using System.Collections.Generic;
using UnityEngine;

public class Inventario : MonoBehaviour
{
    // Lista para guardar nombres de los items
    public List<string> items = new List<string>();

    public void AgregarItem(string nombreItem)
    {
        items.Add(nombreItem);
        Debug.Log("Item agregado al inventario: " + nombreItem);
    }
}
