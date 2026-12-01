using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    public float speed;
    public float rotationSpeed;
    public float jumpSpeed;
    private float yspeed;
    private CharacterController conn;
    public bool isGrounded;
    public bool doubleJump;


    // Start is called before the first frame update
    void Start()
    {
        conn = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        //Made by following Kozmobot Games' Unity 3D platformer tutorials
        float hMove = Input.GetAxis("Horizontal");
        float vMove = Input.GetAxis("Vertical");

        Vector3 moveDirection = new Vector3(hMove, 0 , vMove);
        //moveDirection.Normalize();
        float magnitude = moveDirection.magnitude;
        magnitude = Mathf.Clamp01(magnitude);
        //transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);
        conn.SimpleMove(moveDirection * magnitude * speed);

        yspeed += Physics.gravity.y * Time.deltaTime;
        /*
        if (Input.GetButtonDown("Jump"))
        {
            yspeed = -0.5f;
        }*/

        Vector3 vel = moveDirection * magnitude;
        vel.y = yspeed;
        //transform.Translate(vel * Time.deltaTime);
        conn.Move(vel * Time.deltaTime);

        if (conn.isGrounded)
        {
            yspeed = -0.5f;
            isGrounded = true;
            if (Input.GetButtonDown("Jump"))
            {
                yspeed = jumpSpeed;
                isGrounded = false;
            }
        }

        if(moveDirection != Vector3.zero)
        {
            Quaternion toRotate = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotate, rotationSpeed * Time.deltaTime);
        }
    }
}
