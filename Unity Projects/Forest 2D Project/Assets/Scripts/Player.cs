using System;
using System.Runtime.InteropServices.ComTypes;
using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;

public class Player : MonoBehaviour
{
    [SerializeField] float runSpeed = 5f;
    [SerializeField] float jumpMuscles = 5f;
    [SerializeField] float climbMuscles = 10f;
    Rigidbody2D body2D;
    Animator myAnimator;
    BoxCollider2D myBoxCollider;
    PolygonCollider2D myFeetCollider;
    
    float baseGravityScale;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body2D = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        myBoxCollider = GetComponent<BoxCollider2D>();
        myFeetCollider = GetComponent<PolygonCollider2D>();
        baseGravityScale = body2D.gravityScale;
    }

    //Run Method is called from inside update.  Increases the speed of the character.
    private void Run()
    {
        float controlThrow = CrossPlatformInputManager.GetAxis("Horizontal");
        
        Vector2 playerVelocity = new Vector2(controlThrow * runSpeed, body2D.linearVelocity.y);
        body2D.linearVelocity = playerVelocity;
        FlipSprite();

       MonitorRunState();

    }

    //This function allows for jumping as long as the ground layer is being touched and the key is struck.
    private void Jump()
    {
        bool isJumping = CrossPlatformInputManager.GetButtonDown("Jump");
        //Console.WriteLine("Jumped.");

        if (isJumping && myFeetCollider.IsTouchingLayers(LayerMask.GetMask("Ground")))
        {
            Vector2 jumpVelocity = new Vector2(body2D.linearVelocity.x, jumpMuscles);
            body2D.linearVelocity = jumpVelocity;
        }
    }

    //This function checks if the player is on a ladder and allows for upward movement.
    private void Climb()
    {
        bool onLadder = myBoxCollider.IsTouchingLayers(LayerMask.GetMask("Ladders"));

        //Console.WriteLine("Entered Climbing function.");
        
        if (onLadder)
        {
            //Debug.Log("On ladder");
            //Console.WriteLine("Entered climbing if statement.");
            body2D.gravityScale = 0f;
            float controlThrow = CrossPlatformInputManager.GetAxis("Vertical");
            Vector2 climbVelocity = new Vector2(body2D.linearVelocity.x/3f, controlThrow * climbMuscles);
            body2D.linearVelocity = climbVelocity;
        }
        else
        {
            body2D.gravityScale = baseGravityScale;
        }

        myAnimator.SetBool("Climbing", onLadder);
   
    }


    // Update is called once per frame
    void Update()
    {
        Run();
        Jump();
        Climb();
        MonitorFallState();
    }

    
    //Checks if the player is moving horizontally and forces the correct idle/run animation.
    private void MonitorRunState()
    {
        bool runningCurrently = Mathf.Abs(body2D.linearVelocity.x) > Mathf.Epsilon;
        myAnimator.SetBool("Running", runningCurrently);
    }
    
    //When called, this method inverts the X-axis scale, flipping the facing of the sprite horizontally.
    private void FlipSprite()
    {
        float bodyVelocity = body2D.linearVelocity.x;
        bool runningHorizontally = Mathf.Abs(bodyVelocity) > Mathf.Epsilon;

        if (runningHorizontally)
        {
            transform.localScale = new Vector2(Mathf.Sign(bodyVelocity), 1f);
        }
        
    }
    
    private void MonitorFallState()
    {
       myAnimator.SetBool("Falling", !myBoxCollider.IsTouchingLayers(LayerMask.GetMask("Ground")) && !myBoxCollider.IsTouchingLayers(LayerMask.GetMask("Ladders"))); 
    }
}
