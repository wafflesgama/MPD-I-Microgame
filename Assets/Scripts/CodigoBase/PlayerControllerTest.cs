using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.AI;

public class PlayerControllerTest : MonoBehaviour
{
    public Rigidbody2D body;

    public float moveSpeed = 200f;

    public bool isGrounded = false;
    public LayerMask checkGroundMask;
    public float checkGroundDistance = .7f;

    public bool isJumping = false;
    public float jumpAccel = 200f;

    public bool isCheckingLand = false;
    public float timeToCheckLand = 0.2f;
    private float landCounter;

    private void Update()
    {
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            body.AddForce(Vector2.up * jumpAccel);

            isJumping = true;
            isCheckingLand = false;
            landCounter = 0;
        }
    }
    void FixedUpdate()
    {
        //Check Grounded
        //Line 1 - down
        isGrounded = CheckGround(-transform.up, checkGroundDistance);
        ////Line 2 - diag right
        //isGrounded |= CheckGround(-transform.up + transform.right * 0.5f, checkGroundDistance * 0.9f);
        ////Line 3 - diag left
        //isGrounded |= CheckGround(-transform.up - transform.right * 0.5f, checkGroundDistance * 0.9f);

        //Add Walk Motion
        Vector2 input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

        if (isGrounded && input.x != 0)
            //body.AddForce(Vector2.right * input.x * moveSpeed);
            body.velocity = new Vector2(input.x * moveSpeed * Time.fixedDeltaTime, body.velocity.y);


        if (!isCheckingLand)
        {
            landCounter += Time.fixedDeltaTime;

            if (landCounter > timeToCheckLand)
                isCheckingLand = true;
        }
        else if (isJumping && isGrounded)
        {
            Debug.Log("Landed");
            isJumping = false;
        }

    }


    bool CheckGround(Vector3 dir, float distance)
    {
        Debug.DrawLine(transform.position, transform.position + dir * distance, isGrounded ? Color.green : Color.red);
        return Physics2D.Raycast(transform.position, dir, distance, checkGroundMask);
    }
}
