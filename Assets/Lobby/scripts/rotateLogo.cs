using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rotateLogo : MonoBehaviour
{
    public float rotationSpeed;

    public Vector3 angleRotation;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(angleRotation * rotationSpeed * Time.deltaTime);
    }
}
