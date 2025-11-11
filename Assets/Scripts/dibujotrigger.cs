using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class dibujotrigger : MonoBehaviour
{
    [SerializeField] int sceneToLoad;
    [SerializeField] GameObject fadeout;

    public bolldibujo booldibujo;

    


    private void OnTriggerEnter(Collider other)
    {

        



        if (other.CompareTag("Player"))
        {
            if (booldibujo != null)
            {
                booldibujo.SaveBool("TestBool", true);
                booldibujo.PrintStoredBool();
                Debug.Log("el jugador entro");



                SatrtLoadRoutine();



            }

        }

        
    }

    private void OnTriggerExit(Collider other)
    {
        

        if (other.CompareTag("Player"))
        {
            if (booldibujo != null)
            {
                booldibujo.SaveBool("TestBool", false);
                Debug.Log("el jugador salio");
                booldibujo.PrintStoredBool();

            }
        }
    }
    public void SatrtLoadRoutine()
    {
        StartCoroutine(loadSceneCorrutine());
    }
    private void ChangeScene()
    {

       SceneManager.LoadScene(sceneToLoad);

    }

    IEnumerator loadSceneCorrutine()
    {
        fadeout.SetActive(true);

        yield return new WaitForSeconds(1.2f);

        ChangeScene();
    }
}
