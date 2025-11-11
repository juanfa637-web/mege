using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AnimationMa : MonoBehaviour
{
    [Header("------ fades ------------")]
    [SerializeField] GameObject fadein;
    [SerializeField] GameObject fadeout;

    [Header("-------logometaverso------------")]
    [SerializeField] GameObject logoMetaverse;
    [SerializeField] float timeAnimation;

    [Header("--------logoscentro-----------")]
    [SerializeField] GameObject logoCenigraft;
    [SerializeField] GameObject logoSalada;
    [SerializeField] GameObject logoSennova;
    [SerializeField] float timeLogos;

    [Header("------logoSena-----------")]
    [SerializeField] GameObject logoSena;
    [SerializeField] float timeLogoSena;

    [Header("scenereference")]
    [SerializeField] int scene;

    // Start is called before the first frame update
    void Start()
    {
        //StartCoroutine(StartLogosRutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator start2logos()
    {
        fadein.SetActive(true);

        yield return new WaitForSeconds(1);
    }

    IEnumerator StartLogosRutine()
    {
        fadein.SetActive(true);

        yield return new WaitForSeconds(1);

        logoMetaverse.SetActive(true);

        yield return new WaitForSeconds(timeAnimation);

        fadeout.SetActive(true);

        yield return new WaitForSeconds(1);

        logoCenigraft.SetActive(true);
        logoSalada.SetActive(true);
        logoSennova.SetActive(true);

        yield return new WaitForSeconds(timeLogos);

        logoSena.SetActive(true);

        yield return new WaitForSeconds (timeLogoSena);

        fadeout.SetActive (true);

        yield return new WaitForSeconds(1);

        changescene();

        yield return null;
     
    }



    private void changescene()
    {
        SceneManager.LoadScene(scene);
    }
}
