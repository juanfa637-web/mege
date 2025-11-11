using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class modecam : MonoBehaviour
{
    [Header("cameraReferences")]
    [SerializeField] GameObject fpCamera;
    [SerializeField] GameObject tpCamera;

    [SerializeField] List<SkinnedMeshRenderer> skins;
    public float scrollSpeed = 10.0f;

    void Update()
    {
        
            float scroll = Input.GetAxis("Mouse ScrollWheel");

            if (scroll != 0.0f)
            {
                if (scroll < 0.0f)
                {
                    tpCamera.SetActive(true);
                    fpCamera.SetActive(false);

                    foreach (var skin in skins) 
                    {
                        skin.enabled = true;
                    }
                }
                else if (scroll > 0.0f)
                {
                    tpCamera.SetActive(false);
                    fpCamera.SetActive(true);

                    foreach (var skin in skins) 
                    {
                        skin.enabled = false;
                    }
                }
            }
        
    }

}
