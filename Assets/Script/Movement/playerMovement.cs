using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class playerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Rigidbody2D rb;
    public float speed = 5f;
    public float runSpeed = 10f;
    public float currentSpeed;
    public float jumpForce;
    public Transform GroundCheck;
    public float groundCheckRadius;
    public LayerMask groundLayer;
    private Animator anim;

    private bool canDash = true;
    private bool isDashing;
    public float dashSpeed = 10f;
    public float dashTime = 0.1f;
    private float dashCooldown = 2.5f;
    public bool hasDash = false;
    private bool isBlocking = false;
    public float jumpCD = 0.3f;
    private float jumpTime;

    private bool isWallSliding;
    private float wallSlideSpeed = 2f;
    
    private bool isWallJumping;
    private float wallJumpingDirection;
    private float wallJumpTime = 0.2f;
    private float wallJumpCounter;
    private float wallJumpDuration = 0.4f;
    private Vector2 wallJumpPower = new Vector2(4f, 12f);
    public bool hasWallJump = false;

    public SpriteRenderer sr;

    
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private Transform WallCheck;
    [SerializeField] private Transform WallCheck2;

    void Awake(){
      anim = GetComponentInChildren<Animator>();  
    }
    // Update is called once per frame
    void Update(){

        if (Keyboard.current.fKey.isPressed)
        {
            isBlocking = true;
        }
        else
        {
            isBlocking = false;
        }
        
        if(isDashing){
            return;
        }


        if (Keyboard.current == null){
            return;
        }
        
        
        //Movement
        Vector3 xMovement = Vector3.zero;
        currentSpeed = speed;

        if (Keyboard.current.shiftKey.isPressed){
            currentSpeed = runSpeed;
        }

        if (Keyboard.current != null && !isBlocking){
            if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed){
                xMovement.x += 1;
            }

            if(Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed){
                xMovement.x -=1;
            }

            xMovement = xMovement.normalized * Time.deltaTime * currentSpeed;

            if (xMovement.x > 0) 
            {
                sr.flipX = false;
            }
            else if (xMovement.x < 0){
                sr.flipX = true;        
            }

            if (anim) anim.SetBool("isWalking", xMovement.x != 0);

            transform.position += new Vector3 (xMovement.x, 0, 0);
            //SoundManager.PlaySound(SoundType.movement, .2f);
        }
        
        //dashing
        if(hasDash){
            if(Keyboard.current.kKey.wasPressedThisFrame && canDash && (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)){
                StartCoroutine(Dash());
            }

            if(Keyboard.current.kKey.wasPressedThisFrame && canDash && (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)){
                StartCoroutine(LDash());
            }
        }

        //Jumping
        if (Keyboard.current.spaceKey.wasPressedThisFrame && !isBlocking && Time.time >= jumpTime){
            if(isGrounded()){
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                jumpTime = Time.time + jumpCD;
            }
        }

        bool isGrounded()
        {
            return Physics2D.OverlapCircle(GroundCheck.position, groundCheckRadius, groundLayer);
        }

        if (hasWallJump)
        {
            WallSlide();
            WallJump();
        }
       
    }

    
    private bool isGrounded()
        {
            return Physics2D.OverlapCircle(GroundCheck.position, groundCheckRadius, groundLayer);
        }
    
    private IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(transform.localScale.x * dashSpeed, 0f);
        yield return new WaitForSeconds(dashTime);
        rb.gravityScale = originalGravity;
        isDashing = false;
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    private IEnumerator LDash()
    {
        canDash = false;
        isDashing = true;
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(-transform.localScale.x * dashSpeed, 0f);
        yield return new WaitForSeconds(dashTime);
        rb.gravityScale = originalGravity;
        isDashing = false;
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    void OnTriggerEnter2D(Collider2D other){
        if(other.gameObject.CompareTag("DashPowerUp")){
            hasDash = true;
            Destroy(other.gameObject);
        }
        if (other.gameObject.CompareTag("WallJumpPowerUp"))
        {
            hasWallJump = true;
            Destroy(other.gameObject);
        }
        
    }
    
    
    private bool isWall()
    {
        return (Physics2D.OverlapCircle(WallCheck.position, .2f, wallLayer)) || (Physics2D.OverlapCircle(WallCheck2.position, .2f, wallLayer));
    }

    private bool isWallRight()
    {
        return Physics2D.OverlapCircle(WallCheck.position, .2f, wallLayer);
    }
    private bool isWallLeft()
    {
        return Physics2D.OverlapCircle(WallCheck2.position, .2f, wallLayer);
    }

    private void WallSlide()
    {
        if (isWall() && !isGrounded() && (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed || Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed))
        {
            isWallSliding = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Clamp(rb.linearVelocity.y, -wallSlideSpeed, float.MaxValue));
        }
        else
        {
            isWallSliding = false;
        }
        
    }

    private void WallJump()
    {
        if (isWallSliding)
        {
            isWallJumping  = false;
            wallJumpingDirection = -transform.localScale.x;
            wallJumpCounter = wallJumpTime;

            CancelInvoke(nameof(stopWallJump));
        }
        else
        {
            wallJumpCounter -= Time.deltaTime;
        }

        if(Keyboard.current.spaceKey.wasPressedThisFrame && wallJumpCounter > 0f)
        {
            isWallJumping = true;
            if((Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed) && isWallRight())
            {
                rb.linearVelocity = new Vector2(wallJumpingDirection * wallJumpPower.x, wallJumpPower.y);
            }
            else if((Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed) && isWallLeft())
            {
                rb.linearVelocity = new Vector2(-wallJumpingDirection * wallJumpPower.x, wallJumpPower.y);
            }
            wallJumpCounter = 0f;
        }

        

        Invoke(nameof(stopWallJump), wallJumpDuration);
    }

    void stopWallJump()
    {
        isWallJumping = false;
    }
    
}
