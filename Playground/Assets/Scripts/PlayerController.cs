using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Vector3 movementInput;
    private Vector2 mouseInput;
    private float xRot;

    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform playerCamera;
    [Space]
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private Transform groundCheck;
    [Space]
    [SerializeField] private float speed;
    [SerializeField] private float sensitivity;
    [SerializeField] private float Jumpforce;

    // Update is called once per frame
    private void FixedUpdate()
    {
        movementInput = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical")); //Register WASD
        mouseInput = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")); //Register mouse movement

        MovePlayer();
        MovePlayerCamera();
        isGrounded();
    }

    private void MovePlayer()
    {
        Vector3 MoveVector = transform.TransformDirection(movementInput) * speed; //Get input direction in world space
        rb.AddForce(new Vector3(MoveVector.x, 0f, MoveVector.z), ForceMode.VelocityChange); //Don't multiply speed here to keep y axis unaffected (player would fall very fast otherwise)

        if(Input.GetKeyDown(KeyCode.Space))
        {
            if(isGrounded()) //Checks if ground layer is within given radius of ground check
            {
                rb.AddForce(Vector3.up * Jumpforce, ForceMode.Impulse); //Apply force upwards to simulate jumping, impulse means the force is applied instantaneously
            }
        }
    }

    private void MovePlayerCamera()
    {
        xRot -= mouseInput.y * sensitivity; //X rotation = look up/down, Y rotation = look left/right

        transform.Rotate(0f, mouseInput.x * sensitivity, 0f); //Rotate left/right, rotates player object
        playerCamera.transform.localRotation = Quaternion.Euler(xRot, 0f, 0f); //Rotate up/down, doesn't rotate player object
    }

    private bool isGrounded()
    {
        if (Physics.CheckSphere(groundCheck.position, 0.1f, groundMask)) //Checks if ground layer is within given radius of ground check
        {
            rb.drag = 5f;
            return true;
        }
        else
        {
            rb.drag = 0f;
            return false;
        }
    }
}
