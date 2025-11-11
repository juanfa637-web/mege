using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tpfuncion : MonoBehaviour
{
    [Header("objects")]
    public GameObject user;
    public LayerMask[] selectableLayers;
    public GameObject[] indicatorPrefabs;
    public LayerMask teleportLayer;

    [Header("---")]

    public float maxDistance;

    private GameObject currentIndicator;
    private Vector3 selectedPoint;
    private int currentlayerIndex = -1;

    private void Update()
    {
        
        
            if (Input.GetMouseButton(1))
            {
                ShowIndicator();
            }

            if (Input.GetMouseButtonUp(1))
            {
                TeleportPlayer();
            }
        


    }

    void ShowIndicator()
    {

        Camera activeCamera = GetActiveCamera();

        if (activeCamera != null)
        {
            // spwan raycast
            Ray ray = activeCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.red);

            for (int i = 0; i < selectableLayers.Length; i++)
            {
                // if the ray hits a layer
                if (Physics.Raycast(ray, out hit, maxDistance, selectableLayers[i]))
                {
                    // intance the indicator in the position selcted
                    if (currentIndicator == null || currentlayerIndex != i)
                    {
                        if (currentIndicator != null)
                        {
                            Destroy(currentIndicator);
                        }

                        currentIndicator = Instantiate(indicatorPrefabs[i], hit.point, Quaternion.identity);
                        currentlayerIndex = i;
                    }
                    else
                    {
                        currentIndicator.transform.position = hit.point;
                    }

                    selectedPoint = hit.point;
                    return;


                }
            }

            if (currentIndicator != null)
            {
                Destroy(currentIndicator);
                currentIndicator = null;
                currentlayerIndex = -1;
            }
        }




    }

    Camera GetActiveCamera()
    {
        Camera[] cameras = Camera.allCameras;
        foreach (Camera cam in cameras)
        {
            if (cam.isActiveAndEnabled)
            {
                return cam;
            }
        }
        return null;
    }

    void TeleportPlayer()
    {
        if (currentIndicator != null)
        {
            if (selectableLayers[currentlayerIndex] == teleportLayer)
            {
                user.transform.position = new Vector3(selectedPoint.x, 1, selectedPoint.z);

            }

            Destroy(currentIndicator);
            currentIndicator = null;
            currentlayerIndex = -1;
        }


    }
}
