using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Vector3 movementInput;
    private Vector2 mouseInput;
    private float xRot;

    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform playerCamera;
    [SerializeField] private Transform groundCheck;

    [Header("Movement Settings")]
    [SerializeField] private float speed;
    [SerializeField] private float jumpForce;

    [Header("Camera Settings")]
    [SerializeField] private float sensitivity;

    [Header("Drag Settings")]
    [SerializeField] private float rb_dragValueOnGround;
    [SerializeField] private float rb_dragValueInAir;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float groundCheckRadius = 0.15f;

    private bool jumpQueued = false;
    private bool _isGrounded = true;

    private void Update()
    {
        movementInput = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical")); //Register WASD
        mouseInput = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")); //Register mouse movement

        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
        {
            jumpQueued = true; //Apparently its better to track input in update and apply physics in fixed update hence why the jump codes in movePlayer() or something
        }

        isGrounded();
    }

    private void FixedUpdate()
    {
        MovePlayer(); //Is called in fixed update to stay in sync with physics system
        rb.drag = _isGrounded ? rb_dragValueOnGround : rb_dragValueInAir; //If in air, decrease drag (more speed)
    }

    private void LateUpdate()
    {
        MovePlayerCamera(); //Apparently late update makes camera movement smoother
    }

    private void MovePlayer()
    {
        Vector3 targetVelocity = transform.TransformDirection(movementInput) * speed; //Get input direction in world space

        rb.AddForce(new Vector3(targetVelocity.x - rb.velocity.x, 0f, targetVelocity.z - rb.velocity.z), ForceMode.VelocityChange); //Don't multiply speed here to keep y axis unaffected (player would fall very fast otherwise)
        //rb.velocity = new Vector3(targetVelocity.x, rb.velocity.y, targetVelocity.z);

        if (jumpQueued)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse); //Apply force upwards to simulate jumping, impulse means the force is applied instantaneously
            jumpQueued = false;
        }
    }

    private void MovePlayerCamera()
    {
        xRot -= mouseInput.y * sensitivity; //X rotation = look up/down, Y rotation = look left/right
        xRot = Mathf.Clamp(xRot, -90f, 90f);

        transform.Rotate(0f, mouseInput.x * sensitivity, 0f); //Rotate left/right, rotates player object
        playerCamera.localRotation = Quaternion.Euler(xRot, 0f, 0f); //Rotate up/down, doesn't rotate player object
    }

    private void isGrounded()
    {
        _isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundMask); //Checks if ground layer is within given radius of ground check
    }
}
