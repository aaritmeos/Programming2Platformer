using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Vector2 playerInput = new Vector2();
    public float speed;
    public Rigidbody2D player;
    public LayerMask Ground;
    public enum FacingDirection
    {
        left, right, idle
    }

    void Start()
    {
        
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
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        Vector2 force = new Vector2 (playerInput.x * speed * Time.fixedDeltaTime, 0);
        player.linearVelocityX += force.x;
    }

    public void onMove(InputAction.CallbackContext context)
    {
        playerInput = context.ReadValue<Vector2>();
    }

    public bool IsWalking()
    {
        if (playerInput.x > 0 || playerInput.x < 0)
        {
            return true;
        }
        else
        {
            return false;
        }
            
    }
    public bool IsGrounded()
    {
        return player.Cast(Vector2.down, new RaycastHit2D[1], 0.1f) > 0;
    }

    public FacingDirection GetFacingDirection()
    {
        if (playerInput.x > 0)
        {
            return FacingDirection.right;
        }
        else if (playerInput.x < 0)
        {
            return FacingDirection.left;
        }
        else
        {
            return FacingDirection.idle;
        }
    }
}
