using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    #region HorizontalMovement
    Vector2 playerInput = new Vector2();
    public float speed;
    public Rigidbody2D player;
    public enum FacingDirection
    {
        left, right, idle
    }
    #endregion

    #region Vertical
    public float maxHeight = 3f;
    public float maxTime = 0.5f;
    public float coyoteTime = 3f;

    private float gravity;
    private float jumpSpeed;
    private float terminalSpeed;
    private float timeSinceGround = 0f;

    private bool isJumping = false;
    private Keyboard keyboard;
    #endregion

    void Start()
    {
        player.gravityScale = 0;

        gravity = -2 * maxHeight / Mathf.Pow(maxTime, 2);
        jumpSpeed = 2 * maxHeight / maxTime;
        terminalSpeed = -2 * jumpSpeed;

        keyboard = Keyboard.current;
    }

    void Update()
    {
        // The input from the player needs to be determined and
        // then passed in the to the MovementUpdate which should
        // manage the actual movement of the character.

        MovementUpdate(playerInput);
        if (IsGrounded() == true)
        {
            Debug.Log("Grounded");
        }

        if (keyboard.spaceKey.wasPressedThisFrame && IsGrounded() == true)
        {
            isJumping = true;
        }

        if (!IsGrounded())
        {
            timeSinceGround += Time.deltaTime;
            if (timeSinceGround < coyoteTime && keyboard.spaceKey.wasPressedThisFrame)
            {
                isJumping = true;
            }
        }
        else if (IsGrounded() == true)
        {
            timeSinceGround = 0f;
        }
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        Vector2 force = new Vector2 (playerInput.x * speed * Time.fixedDeltaTime, 0);//make force take player's input and multiply by speed and time
        player.linearVelocityX += force.x;//apply the x value of force constantly to the player's rigidbody
        player.linearVelocityX = Mathf.Clamp(player.linearVelocityX, -speed, speed);
        if (playerInput.x == 0)
        {
            player.linearVelocityX = 0;
        }
    }

    private void FixedUpdate()
    {
        if (!IsGrounded())
        {
            player.linearVelocityY += gravity * Time.fixedDeltaTime;
            player.linearVelocityY = Mathf.Clamp(player.linearVelocityY, terminalSpeed, player.linearVelocityY);
        }
        else
        {
            player.linearVelocityY = 0;
        }

        if (isJumping)
        {
            isJumping = false;
            player.linearVelocityY = jumpSpeed;
        }
    }

    public void onMove(InputAction.CallbackContext context) //read the player's input
    {
        playerInput = context.ReadValue<Vector2>(); //make the input into a Vector2 and assign it to playerInput
    }

    public bool IsWalking()
    {
        if (playerInput.x > 0 || playerInput.x < 0) //if playerInput is anything else than 0
        {
            return true; //IsWalking is true
        }
        else
        {
            return false; //in any other case, it's false
        }
            
    }
    public bool IsGrounded()
    {
        return player.Cast(Vector2.down, new RaycastHit2D[1], 0.1f) > 0;
    }

    public FacingDirection GetFacingDirection()
    {
        if (playerInput.x > 0) //if playerInput is more than 0
        {
            return FacingDirection.right; //player is facing right
        }
        else if (playerInput.x < 0) //if playerInput is less than 0
        {
            return FacingDirection.left; //player is facing left
        }
        else
        {
            return FacingDirection.idle; //player is not moving in any other case
        }
    }
}
