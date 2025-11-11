using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class thirdPersonCam : MonoBehaviour
{
    [Header("References")]
    public Transform orientation;
    public Transform user;
    public Transform playerObj;
    public Rigidbody rb;

    public float rotationSpeed;

    private void Start()
    {
        // find the character selcted
        GameObject obj = GameObject.FindWithTag("Player");
        if (obj != null)
        {
            playerObj = obj.transform;
        }
        else
        {
            Debug.LogError("no objects found with this tag.");
        }
    }
    private void Update()
    {
        
            // rotate orientatin;
            Vector3 viewDir = user.position - new Vector3(transform.position.x, user.position.y, transform.position.z);
            orientation.forward = viewDir.normalized;

            // rotate user object
            float horizontalInput = Input.GetAxis("Horizontal");
            float verticalInput = Input.GetAxis("Vertical");
            Vector3 inputDir = orientation.forward * verticalInput + orientation.right * horizontalInput;

            if (inputDir != Vector3.zero)
                playerObj.forward = Vector3.Slerp(playerObj.forward, inputDir.normalized, Time.deltaTime * rotationSpeed);
        


    }
}
