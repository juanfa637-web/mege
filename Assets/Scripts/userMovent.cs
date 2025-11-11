using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class userMovent : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float moveSpeed;
    public float walkSpeed;
    public float sprintSpeed;


    [SerializeField] float groundDrag;

    [Header("keybinds")]
    public KeyCode sprintkey = KeyCode.LeftShift;


    [Header("Ground Check")]
    [SerializeField] float playerHeight;
    [SerializeField] LayerMask whatIsGround;
    [SerializeField] bool grounded;

    [SerializeField] Transform orientation;

    [Header("Refecences")]
    //public GameObject mark;
    public Animator miAni;

    float horizontalInput;
    float verticalInput;

    Vector3 moveDirection;

    Rigidbody rb;

    public MovementState state;
    public enum MovementState
    {
        walking,
        sprinting
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        miAni = gameObject.GetComponentInChildren<Animator>();
    }


    private void Update()
    {
        
            // ground check
            grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, whatIsGround);
            Debug.DrawRay(transform.position, Vector3.down * (playerHeight * 0.5f + 0.2f), Color.red);

            MyInput();
            SpeedControl();
            StateHandler();

            // handle drag
            if (grounded)
                rb.drag = groundDrag;
            else
                rb.drag = 0;

            if (Input.GetKeyUp(sprintkey))
            {
                miAni.SetBool("IsRuning", false);
            }
        

    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        //animator
        miAni.SetFloat("XSpeed", horizontalInput);
        miAni.SetFloat("YSpeed", verticalInput);
    }

    private void StateHandler()
    {
        // Mode - Sprinting
        if (grounded && Input.GetKey(sprintkey))
        {
            state = MovementState.sprinting;
            moveSpeed = sprintSpeed;
            miAni.SetBool("IsRuning", true);
        }

        // Mode - Walking
        else if (grounded)
        {
            state = MovementState.walking;
            moveSpeed = walkSpeed;
        }
    }

    private void MovePlayer()
    {
        // calculate movement direction
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        rb.AddForce(moveDirection.normalized * moveSpeed * 10, ForceMode.Force);
    }

    private void SpeedControl()
    {
        Vector3 flaVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

        // limit velocity if needed
        if (flaVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flaVel.normalized * moveSpeed;
            rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
        }
    }
}

