using UnityEngine;

public class player_comtroller : MonoBehaviour
{
    private Animator playerAnimator;//controlar animações
    private Rigidbody2D playerRB;//controlar animação
    private SpriteRenderer playerSprites;

    public Transform groundchek;
    public bool isGround = false;

    

    public float speed;
    public float run = 0.0f;

    public bool jump = false;
    public float jumpForce;
    public int numberJumps = 0;
    public int MaxJump = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is create
    void Start()
    {
        playerAnimator = GetComponent<Animator>();
        playerRB = GetComponent<Rigidbody2D>();
        playerSprites = GetComponent<SpriteRenderer>();
        
    }

    // Update is called once per frame
    void Update() 

    {
        isGround = Physics2D.Linecast(transform.position, groundchek.position, 1 << LayerMask.NameToLayer("chao"));
        playerAnimator.SetBool("isGrounded", isGround);
        run = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jump = true;
            playerAnimator.SetBool("jump", jump);
        }
        TrocaAnim();
        


        



    }

    private void FixedUpdate()
    {
        MovePlayer(run);
        if (jump)
        {
            PlayerJump();
        }
    }

    void MovePlayer(float movimentoH)
    {
        playerRB.linearVelocity = new Vector2(movimentoH * speed, playerRB.linearVelocity.y);

        if (run >= 0)
        {
            playerSprites.flipX = false;

        }
        else
        {
            playerSprites.flipX = true; 
        }
    }

    void PlayerJump()
    {
        if (isGround)
        {
            playerRB.AddForce(new Vector2(0f, jumpForce));
            isGround = false;
        }
        jump = false; 
    }

    void TrocaAnim()
    {
        playerAnimator.SetBool("walk", playerRB.linearVelocity.x != 0);
        playerAnimator.SetBool("jump", !isGround);
    }
}
