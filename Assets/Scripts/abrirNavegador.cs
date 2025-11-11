using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class abrirNavegador : MonoBehaviour
{


    [Header("------------------- links ------------------------")]
    public string libroCatasis;
    public string libroEllaToda;
    public string libroEstrellas;
    public string libroSonata;

    private Camera mainCamera;

    void Start()
    {
        // Asignar la cámara principal
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("No se encontró una cámara principal. Asegúrate de que exista una cámara con el tag 'MainCamera'.");
        }
    }

    void Update()
    {
        // Detectar clic izquierdo
        if (Input.GetMouseButtonDown(0))
        {
            if (mainCamera != null)
            {
                // Crear el raycast desde la cámara principal hacia donde está el mouse
                Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;

                // Lanzar el raycast
                if (Physics.Raycast(ray, out hit))
                {
                    // Comprobar si el objeto colisionado tiene el tag "Cubo"
                    if (hit.collider.CompareTag("LIBRO CARTASIS"))
                    {
                        EjecutarFuncion(libroCatasis);
                    }

                    if(hit.collider.CompareTag("LIBRO ELLA TODA"))
                    {
                        EjecutarFuncion(libroEllaToda);
                    }

                    if(hit.collider.CompareTag("LIBRO ESTRELLAS"))
                    {
                        EjecutarFuncion(libroEstrellas);
                    }

                    if(hit.collider.CompareTag("LIBRO SONATA"))
                    {
                        EjecutarFuncion (libroSonata);
                    }
                }
            }
            else
            {
                Debug.LogWarning("No se encontró una cámara principal.");
            }
        }
    }


    void EjecutarFuncion(string link)
    {
        Application.OpenURL(link);
    }


    

}




