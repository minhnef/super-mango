using System;
using System.Collections;
using UnityEngine;

public class Player_Script : MonoBehaviour
{
    [SerializeField]
    private float speed = 5f;

    [SerializeField]
    private float jumpForce = 10f;

    [SerializeField]
    private LayerMask groundLayer;
    [SerializeField]
    private LayerMask itemLayer;

    [SerializeField]
    private Transform groundCheck;

    private Animator animator;
    private bool isGrounded;
    [SerializeField]
    private Rigidbody2D rb;

    [SerializeField]
    private SpriteRenderer spriteRenderer;
    private bool isInvincible = false;
    public float invincibleDuriation = 3.3f;
    public float blinkInterval = 0.1f;
    private Collider2D playerCollider;

    //nhan sat thuong va tru mau
    [SerializeField]
    private HealthBar healthBar;
    private float recentHp;

    //CheckPoint - luu vi tri hoi sinh va kho do
    private CheckPoint_Script lastCheckPoint;
    public Transform respawn;
    public InventorySlot[] savedInventory;
    public InventorySlot[] recentInventory;



    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerCollider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        recentHp = 100;
        healthBar.HPUpdate(recentHp, 100);

    }

    void Update()
    {
        Movement();
        Jump();
        UpdateAnimation();
        if (recentHp <= 0)
        {
            Respawn();
        }
    }

    private void Movement()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocityY);
        if (moveInput > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (moveInput < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    private void Jump()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 1f, groundLayer);
        if (Input.GetButtonDown("Jump") && isGrounded == true)
        {
            rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
        }

    }

    private void UpdateAnimation()
    {
        bool isRunning = Mathf.Abs(rb.linearVelocity.x) > 0.1f;
        bool isJumping = !isGrounded;
        animator.SetBool("Run", isRunning);
        animator.SetBool("Jump", isJumping);

    }

    //xu ly va cham va nhan sat thuong
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Trap"))
        {
            if (isInvincible == true)
            {
                Physics2D.IgnoreCollision(playerCollider, collision, true);
                return;
            }
            else
            {
                //Debug.Log(collision.gameObject.name);
                StartCoroutine(InvincibleTime(collision));
                recentHp = recentHp - 20;
                healthBar.HPUpdate(100, recentHp);
                
            }
        }

        if (collision.CompareTag("CheckPoint"))
        {
            lastCheckPoint = collision.GetComponent<CheckPoint_Script>();
            respawn = lastCheckPoint.savePosition;
            savedInventory = lastCheckPoint.savedInventory;
        }

    }
    private void Respawn()
    {
        this.transform.position = respawn.position;
        recentHp = 100;
        healthBar.HPUpdate(recentHp, recentHp);
        recentInventory = savedInventory;
    }

    private IEnumerator InvincibleTime(Collider2D collider)
    {
        isInvincible = true;
        Physics2D.IgnoreCollision(playerCollider, collider, true);
        float elasped = 0f;
        Color nomalColor = spriteRenderer.color;
        Color invinciColor = new Color(nomalColor.r, nomalColor.g, nomalColor.b, 0.3f);

        while (elasped < invincibleDuriation)
        {
            spriteRenderer.color = invinciColor;
            yield return new WaitForSeconds(blinkInterval);
            spriteRenderer.color = nomalColor;
            yield return new WaitForSeconds(blinkInterval);
            elasped += blinkInterval * 2;
        }

        spriteRenderer.color = nomalColor;


        isInvincible = false;
        Physics2D.IgnoreCollision(playerCollider, collider, false);

    }
}
