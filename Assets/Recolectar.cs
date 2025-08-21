// --original solo recoge y desaparece objeto--
// using UnityEngine;

// public class Recolectar : MonoBehaviour
// {
//     void OnTriggerEnter(Collider other)
//     {
//         if (other.CompareTag("Item"))
//         {
//             Destroy(other.gameObject);
//             Debug.Log("¡Item recogido!");
//         }
//     }
// }

using UnityEngine;

public class Recolectar : MonoBehaviour
{
    private Inventario inventario;

    private void Start()
    {
        // Buscamos el componente Inventario en el mismo GameObject
        inventario = GetComponent<Inventario>();
        if (inventario == null)
        {
            Debug.LogError("No se encontró el componente Inventario en el GameObject.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Recolectable"))
        {
            string nombreItem = other.gameObject.name;

            if (inventario != null)
            {
                inventario.AgregarItem(nombreItem);  // Llamamos al método para agregar el item
                Debug.Log("Item recogido: " + nombreItem);
            }
            else
            {
                Debug.LogWarning("Inventario no asignado, no se puede agregar el item.");
            }

            Destroy(other.gameObject);  // Destruye el objeto recolectado
        }
    }
}

