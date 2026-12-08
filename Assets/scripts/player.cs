using System.Diagnostics.Contracts;
using UnityEngine;

public class player : MonoBehaviour
{
    [Header("movement")]
    public CharacterController controller;
    public Camera cam;

    public float speedAcceleration;
    public float speedDeacceleration;
    public float topSpeed;
    float movementSpeed;
    public float turnTopSpeed;
    public float turnAcceleration;
    public float turnDeacceleration;
    public float turnToLinearWeight;
    float turnSpeed;
    float yawAngle;

    public float gravityScale;
    float gravitySpeed;
    public float gravityMax;

    Vector2 moveDir;

    [Header("jumping")]
    public float jumpForce;
    public float checkLength;
    public LayerMask groundMask;
    public float maxJumpTime;
    public float airDragToLinearWeight;
    public float airDragToTurnWeight;
    float jumpTimer;

    [Header("breaking")]
    public float breakToLinearWheight;
    [HideInInspector]public int breaksInRow;

    void Update()
    {
        float isMoving = Input.GetAxisRaw("Vertical");
        float isRotating = Mathf.Abs(Input.GetAxisRaw("Horizontal"));

        move(Mathf.Abs(isMoving));
        jump(out float isGrounded);

        if(controller.velocity.magnitude < 0.1f)
        {
            breaksInRow = 0;
        }

        float turnToLinear = turnToLinearWeight * turnSpeed;
        float airDragToLinear = (1.0f - isGrounded) * airDragToLinearWeight;
        float airDragToTurn = (1.0f - isGrounded) * airDragToTurnWeight;
        float breakToLinear = breaksInRow * breakToLinearWheight;
        movementSpeed = Mathf.MoveTowards(movementSpeed, isMoving * (topSpeed + turnToLinear + airDragToLinear + breakToLinear), Mathf.Lerp(speedDeacceleration, speedAcceleration, Mathf.Abs(isMoving)) * Time.deltaTime);
        turnSpeed = Mathf.MoveTowards(turnSpeed, isRotating * (turnTopSpeed + airDragToTurn), Mathf.Lerp(turnDeacceleration, turnAcceleration, isMoving) * Time.deltaTime);
        transform.eulerAngles = new Vector3(0.0f, yawAngle + 45, 0.0f);

        yawAngle += moveDir.x * turnSpeed * Time.deltaTime;
    }
    
    void jump(out float grounded)
    {
        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, checkLength, groundMask);
        grounded = isGrounded ? 1.0f : 0.0f;

        if (Input.GetButtonDown("jump") && isGrounded)
        {
            jumpTimer = maxJumpTime;
            gravitySpeed = 0;
        }
        if (Input.GetButton("jump") && jumpTimer > 0)
        {
            jumpTimer -= Time.deltaTime;
            gravitySpeed += jumpForce * Time.deltaTime;
        }
        if (Input.GetButtonUp("jump") || jumpTimer == 0)
        {
            jumpTimer = 0;
        }

        if (isGrounded && !Input.GetButton("jump")) gravitySpeed = 0;
    }
    void move(float isMoving)
    {
        float camYaw = Mathf.Deg2Rad * (cam.transform.eulerAngles.y - yawAngle);
        if (isMoving > 0) moveDir = new Vector2(Input.GetAxisRaw("Horizontal"), Mathf.Abs(Input.GetAxisRaw("Vertical")));

        Vector3 xzMovement = (moveDir.y * -new Vector3(Mathf.Cos(camYaw), 0.0f, Mathf.Sin(camYaw))).normalized;
        if (!Input.GetButton("jump") || jumpTimer <= 0) gravitySpeed = Mathf.Max(gravitySpeed - gravityScale * Time.deltaTime, gravityMax);
        controller.Move((xzMovement * movementSpeed + Vector3.up * gravitySpeed) * Time.deltaTime);
    }
}
