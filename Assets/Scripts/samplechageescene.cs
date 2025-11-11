using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class samplechageescene : MonoBehaviour
{
    [SerializeField] int sceneToLoad;
    [SerializeField] GameObject fadeout;

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {

            SatrtLoadRoutine();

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