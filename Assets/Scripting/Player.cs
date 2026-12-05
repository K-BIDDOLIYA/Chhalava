using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 3f;
    public float runspeed = 6f;

    private CharacterController controller;
    private Vector3 velocity;

    public bool canMove = false;

    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        HandleMovement();
    }

    void HandleMovement()
    {
        if (!canMove)
            return;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
    
    Vector3 direction = transform.right * horizontal + transform.forward * vertical;

    direction = Vector3.ClampMagnitude(direction, 1f);

    float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runspeed : walkSpeed;

    controller.Move(direction * currentSpeed * Time.deltaTime);
    }
}







