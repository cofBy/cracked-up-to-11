using UnityEngine;
using UnityEngine.UI;

public class player : MonoBehaviour
{
    [Header("movement")]
    public CharacterController controller;
    public Camera cam;

    public float speedAcceleration;
    public float speedDeacceleration;
    public float topSpeed;
    public float movementSpeed;
    public float turnTopSpeed;
    public float turnAcceleration;
    public float turnDeacceleration;
    public float turnToLinearWeight;
    float turnSpeed;

    public float gravityScale;
    float gravitySpeed;
    public float gravityMax;

    float damageToLinear;
    
    [HideInInspector]public float isMoving;
    Vector2 moveDir;

    [Header("jumping")]
    public float jumpForce;
    public float checkLength;
    public LayerMask groundMask;
    public float maxJumpTime;
    public float airDragToLinearWeight;
    public float airDragToTurnWeight;
    float jumpTimer;
    public float jumpInputTime;
    float jumpInputTimer;
    public float absMaxSpeed;

    [Header("breaking")]
    public gameLogic gameLogic;
    public float breakToLinearWheight;
    public int breaksInRow;

    [Header("damage")]
    public speedometer speedometer;
    public float timeToDamage;
    public float damageDamping;
    float damageTimer;


    [Header("polish")]
    public Animator anim;
    public float minStepTime;
    public float maxStepTime;
    float stepIntrevals;
    float stepTimer;
    public float madTime;
    float madTimer;
    public ParticleSystem runningParticles;

    void Start()
    {
        float turnToLinear = turnToLinearWeight * turnTopSpeed;
        float airDragToLinear = airDragToLinearWeight * 1.0f;
        float breakToLinear = (gameLogic.breakables.Length - 1) * breakToLinearWheight;
        absMaxSpeed = topSpeed + turnToLinear + airDragToLinear + breakToLinear;
        speedometer.maxValue = absMaxSpeed;
    }
    void Update()
    {
        float isRotating = Mathf.Abs(Input.GetAxisRaw("Horizontal"));
        if (Input.GetAxisRaw("Vertical") == 1) isMoving = 1;

        damageTimer -= Time.deltaTime;

        if (isMoving == 1.0) anim.speed = movementSpeed / 5.0f;

        damageToLinear = Mathf.Max(damageToLinear - damageDamping * Time.deltaTime, 0.0f);

        anim.SetInteger("vel", (int)isMoving);
        move();
        jump(out float isGrounded);

        if(controller.velocity.magnitude < 0.1f)
        {
            breaksInRow = 0;
        }

        speedometer.value = movementSpeed;

        float turnToLinear = turnToLinearWeight * turnSpeed;
        float airDragToLinear = (1.0f - isGrounded) * airDragToLinearWeight;
        float airDragToTurn = (1.0f - isGrounded) * airDragToTurnWeight;
        float breakToLinear = breaksInRow * breakToLinearWheight;
        movementSpeed = Mathf.MoveTowards(movementSpeed, isMoving * (topSpeed + turnToLinear + airDragToLinear + breakToLinear - damageToLinear), Mathf.Lerp(speedDeacceleration, speedAcceleration, isMoving) * Time.deltaTime);
        movementSpeed = Mathf.Max(movementSpeed, 0);
        turnSpeed = Mathf.MoveTowards(turnSpeed, isRotating * (turnTopSpeed + airDragToTurn), Mathf.Lerp(turnDeacceleration, turnAcceleration, isMoving) * Time.deltaTime);

        transform.eulerAngles += Vector3.up * moveDir.x * turnSpeed * Time.deltaTime;

        stepIntrevals =  Mathf.Lerp(minStepTime, maxStepTime, movementSpeed / absMaxSpeed);
        if (isMoving == 1 && isGrounded == 1)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer < 0)
            {
                stepTimer = stepIntrevals;
                FEEL.PlaySound("footstep");
            }
        }

        if (isMoving == 1)
        {
            madTimer -= Time.deltaTime;
            if (madTimer < 0)
            {
                madTimer += madTime + Random.Range(-1.0f, 1.0f);
                FEEL.PlaySound("mad" + Random.Range(1, 4));
            }
        }
        ParticleSystem.EmissionModule emission = runningParticles.emission;
        emission.rateOverTime = isGrounded;
    }
    
    public void hit(float damageAmount)
    {
        if (damageTimer < 0)
        {
            damageTimer = timeToDamage;
            damageToLinear += damageAmount;
        }
    }

    void jump(out float grounded)
    {
        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, checkLength, groundMask);
        grounded = isGrounded ? 1.0f : 0.0f;

        if (Input.GetButtonDown("jump")) jumpInputTimer = jumpInputTime;
        jumpInputTimer -= Time.deltaTime;

        if (jumpInputTimer > 0 && isGrounded)
        {
            jumpTimer = maxJumpTime;
            gravitySpeed = 0;
            jumpInputTimer = 0;
            FEEL.PlaySound("footstep"); 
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
    void move()
    {
        float camYaw = Mathf.Deg2Rad * (cam.transform.eulerAngles.y - transform.eulerAngles.y);
        moveDir = new Vector2(Input.GetAxisRaw("Horizontal"), isMoving);

        Vector3 xzMovement = (moveDir.y * -new Vector3(Mathf.Cos(camYaw), 0.0f, Mathf.Sin(camYaw))).normalized;
        if (!Input.GetButton("jump") || jumpTimer <= 0) gravitySpeed = Mathf.Max(gravitySpeed - gravityScale * Time.deltaTime, gravityMax);
        controller.Move((xzMovement * movementSpeed + Vector3.up * gravitySpeed) * Time.deltaTime);
    }
}
