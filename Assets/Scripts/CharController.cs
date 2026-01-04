using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CharController : MonoBehaviour
{
    [Header("Movement")]
    public float speed     = 5f;
    public float turnSpeed = 10f;

    [Header("Jump / Gravity")]
    public float jumpHeight = 1f;
    public float gravity    = -9.81f;

    [Header("Footstep Settings")]
    public float footstepInterval = 0.2f; // seconds between steps
    private float footstepTimer = 0f;

    CharacterController controller;
    Vector3 velocity;
    Animator animator;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        float camYaw = Camera.main.transform.eulerAngles.y;
        transform.rotation = Quaternion.Euler(0f, camYaw, 0f);
    }

    void Update()
    {
        // 1) Read input
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // 2) Make it camera‐relative
        float camYaw = Camera.main.transform.eulerAngles.y;
        Quaternion yawOnly = Quaternion.Euler(0f, camYaw, 0f);
        Vector3 input = new Vector3(h, 0f, v);
        Vector3 camRelative = yawOnly * input;

        // 3) Rotate character toward movement dir
        if (camRelative.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(camRelative);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                turnSpeed * Time.deltaTime
            );
        }

        // 4) Horizontal motion
        Vector3 move = camRelative * speed;

        // 5) Jump & gravity
        if (controller.isGrounded && velocity.y < 0f)
            velocity.y = 0f;

        if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
            velocity.y += Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;

        // 6) Combine and move
        // — since velocity.x/z are always zero, adding the full Vector3 just gives you the vertical
        Vector3 finalMotion = move + velocity;
        controller.Move(finalMotion * Time.deltaTime);

        float moveSpeed = input.magnitude;
        animator.SetFloat("Speed", moveSpeed, 0.1f, Time.deltaTime);
        
        bool isGrounded = controller.isGrounded;
        bool isMoving = new Vector3(controller.velocity.x, 0f, controller.velocity.z).magnitude > 0.1f;

        if (isGrounded && isMoving)
        {
            footstepTimer += Time.deltaTime;
            if (footstepTimer >= footstepInterval)
            {
                AudioManager.Instance?.PlayFootstepSfx();
                footstepTimer = 0f;
            }
        }
        else
        {
            footstepTimer = 0f;
        }
    }
}
