using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class walk : MonoBehaviour
{
    public CharacterController controller;
    public float speed;
    public Vector3 velocity;
    public float gravity;
    public Transform groundCheck;
    public float graunddistance = 0.4f;
    public LayerMask graundmask;
    bool Grounded;
    public float jumpForce;
    public Vector3 move;
    public bool UseGravity;
    public bool CanMove;
    void Update()
    {
        controller.Move(velocity * Time.deltaTime);

        if(UseGravity){
            velocity.y += gravity * Time.deltaTime;
        }
        bool previousGrounded = Grounded;
        Grounded = Physics.CheckSphere(groundCheck.position, graunddistance, graundmask);
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        move = transform.right * x + transform.forward * y;

        if (CanMove)
        {
            controller.Move(move * speed * Time.deltaTime);
        }


        if(Grounded && velocity.y < 0)
        {
            velocity.y = -4f;
        }
        if(Input.GetKeyDown(KeyCode.Space)){
            Jump();
        }
    }
    public void Jump()
    {
        if (Grounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        }
    }
}
