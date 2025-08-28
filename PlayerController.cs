using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public float movementSpeed = 0.5f;
    private Rigidbody2D rb;
    private Animator anim;    
    private string[] animations = new string[]{"stop", "right", "left", "up", "down"};

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 currentPos = rb.position;
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        Vector2 inputVector = new Vector2(horizontalInput, verticalInput);
        Vector2 movement = inputVector * movementSpeed;
        Vector2 newPos = currentPos + movement * Time.fixedDeltaTime;        
        if(horizontalInput > 0f) {
            SetAnimation("right", "run_right");            
        }
        if(horizontalInput < 0f) {
            SetAnimation("left", "run_left");            
        }
        if(verticalInput > 0f) {
            SetAnimation("up", "run_up");            
        }
        if(verticalInput < 0f) {
            SetAnimation("down", "run_down");
        }
        rb.MovePosition(newPos);        
        if(horizontalInput == 0f && verticalInput == 0f) {
            SetAnimation("stop", "player_idle");
        }
    }

    private void SetAnimation(string trigger, string name) {        
        for(int i = 0; i < animations.Length; i++) {
            if(trigger == animations[i]) {
                bool isRunning = anim.GetCurrentAnimatorStateInfo(0).IsName(name) && anim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f;
                if(!isRunning) {
                    anim.SetTrigger(animations[i]);
                }
            }
            else {
                anim.ResetTrigger(animations[i]);
            }
        }
    }

}