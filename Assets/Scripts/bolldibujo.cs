using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bolldibujo : MonoBehaviour
{
    private const string BoolKey = "TestBool";

    void Start()
    {
        // Ejemplo: Guardar y mostrar un valor inicial
        //SaveBool(BoolKey, true);
        //PrintStoredBool();

        // Ejemplo: Cambiar el valor a false y mostrarlo
        //SaveBool(BoolKey, false);
        //PrintStoredBool();
        StartInFalse();
    }

    public void StartInFalse()
    {
        SaveBool(BoolKey, false);
        PrintStoredBool();
    }


    // Método para guardar un bool en PlayerPrefs
    public void SaveBool(string key, bool value)
    {

        PlayerPrefs.SetInt(key, value ? 1 : 0);
        PlayerPrefs.Save(); // Guarda todos los cambios en disco

        //PlayerPrefs.SetInt(key, value ? 1 : 0);
        //PlayerPrefs.Save(); // Guarda todos los cambios en disco
    }

    // Método para cargar un bool desde PlayerPrefs
    public bool LoadBool(string key)
    {
        return PlayerPrefs.GetInt(key, 0) == 1;
    }

    // Método para mostrar el valor almacenado en la consola
    public void PrintStoredBool()
    {
        bool value = LoadBool(BoolKey);
        Debug.Log("El valor almacenado es: " + value);
    }
}
