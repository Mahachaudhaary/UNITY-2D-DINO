using UnityEngine;
using UnityEngine.InputSystem;

public class MyDinoMove : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float groundDistance = 0.85f;
    [SerializeField] private LayerMask groundLayer;

    private Transform groundCheck;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;

    private bool isGrounded;
    private bool pendingJump;
    private bool isDead;

    private float hInput;

    private static readonly int IsWalkHash = Animator.StringToHash("iswalk");
    private static readonly int IsJumpingHash = Animator.StringToHash("isJumping");
    private static readonly int DeadTriggerHash = Animator.StringToHash("triggerded");

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        GameObject gc = new GameObject("GroundCheck");
        gc.transform.SetParent(transform);
        gc.transform.localPosition = new Vector2(0f, -1.0f);
        groundCheck = gc.transform;
    }

    void Update()
    {
        if (isDead) return;

        var kb = Keyboard.current;
        if (kb == null) return;

        hInput = 0f;
        if (kb.dKey.isPressed) hInput = 1f;
        if (kb.aKey.isPressed) hInput = -1f;

        if (hInput != 0f)
            sr.flipX = hInput < 0f;

        anim.SetBool(IsWalkHash, hInput != 0f);

        // ✅ OVERLAP CIRCLE — more reliable than raycast for ground check
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            0.2f,
            groundLayer
        );

        // ✅ DEBUG — remove after fixing
        Debug.Log("isGrounded: " + isGrounded + " | Layer: " + groundLayer.value);

        if (kb.spaceKey.wasPressedThisFrame && isGrounded)
        {
            pendingJump = true;
            Debug.Log("JUMP TRIGGERED");
        }
    }

    void FixedUpdate()
    {
        if (isDead) return;

        rb.linearVelocity = new Vector2(
            hInput * moveSpeed,
            rb.linearVelocity.y
        );

        if (pendingJump)
        {
            // ✅ Reset Y velocity before jumping so previous fall doesn't interfere
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            pendingJump = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name.StartsWith("Saw"))
        {
            Debug.Log("Dino Dead");
            isDead = true;
            rb.linearVelocity = Vector2.zero;
            anim.SetTrigger(DeadTriggerHash);
        }
    }

    // ✅ Gizmo now shows the overlap circle instead of raycast line
    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, 0.2f);
    }
}