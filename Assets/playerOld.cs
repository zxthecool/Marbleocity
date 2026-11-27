using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerOld : MonoBehaviour
{

    public float speed;
    public float rotationSpeed;
    public float jumpSpeed;
    private float yspeed;
    private Rigidbody conn;
    public bool isGrounded;
    public bool doubleJump;
    private Vector3 moveDirection;
    private Vector3 moveInput;
    private bool colliding;
    public float extraGravity;
    public int playerScore = 0;
    public Vector3 startPos;


    public Camera cameraMain;
    public Collider plane;
    public GameObject obstacle;
    private GameObject newObstacle;

    [SerializeField] private Transform myTransform;
    [SerializeField] private Transform targetTransform;

    public GameObject mouseObject;

    private Vector3 cylinderSize;
    private Vector3 cylinderSmall;
    public bool goalReached = false;
    public bool spawnAnimHalf = false;
    public GameObject cylinder;
    private float interpolationTime;
    public bool justSpawned = true;


    // Start is called before the first frame update
    void Start()
    {
        conn = GetComponent<Rigidbody>();
        startPos = transform.position;
        cameraMain = Camera.main;

        cylinder = transform.GetChild(0).gameObject;
        cylinderSize = new Vector3(1.028741f, 38.17842f, 1.028741f);
        cylinderSmall = new Vector3(0.002017994f, 38.17842f, 0.002017994f);
        interpolationTime = .00001f;
        GetComponent<MeshRenderer>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        float hMove = Input.GetAxis("Horizontal");
        float vMove = Input.GetAxis("Vertical");

        moveDirection = new Vector3(hMove, 0 , vMove);

        var matrix = Matrix4x4.Rotate(Quaternion.Euler(0,45,0));
        var skewedInput = matrix.MultiplyPoint3x4(moveDirection);

        //moveDirection.Normalize();
        moveInput = Vector3.ClampMagnitude(skewedInput, 1f);
        //float magnitude = moveDirection.magnitude;
        //moveInput = Mathf.Clamp01(magnitude);
        //conn.velocity(moveDirection * magnitude * speed);


        //var relative = (transform.position + moveInput) - transform.position;
        //var rot = Quaternion.LookRotation(relative.Vector3.up);
        //transform.rotation = rot;

        if (conn.velocity.y == 0)
        {
            //yspeed = -0.5f;
            isGrounded = true;
            if (Input.GetButtonDown("Jump"))
            {
                //yspeed = jumpSpeed;
                //moveInput.y = yspeed;
                isGrounded = false;
                conn.AddForce(new Vector3(0,jumpSpeed,0));
            }
        }
        //adds extra gravity when going up or down in the air
        else if(conn.velocity.y > 1 && !colliding || conn.velocity.y < -1 && !colliding)
        {
            isGrounded = false;
            conn.AddForce(new Vector3(0,-extraGravity,0));
        }
        //adds force to ramp descent to gain extra velocity
        else if (conn.velocity.y < -1 && colliding)
        {
            //isGrounded = false;
            conn.AddForce(new Vector3(0,-1,0));
        }

        spawnAnim(justSpawned);
        spawnAnim(goalReached);
    }

    private void spawnAnim(bool spawnOrGoal)
    {
        if (spawnOrGoal)
        {
            interpolationTime = Mathf.Clamp01(interpolationTime + Time.deltaTime *.01f);
            //cylinder.transform.Rotate(0.0f, 0.0f, 0.0f, Space.World);
            if (!spawnAnimHalf)
            {
                cylinder.SetActive(true);
                cylinder.transform.localScale = Vector3.Lerp(cylinder.transform.localScale, cylinderSize, interpolationTime);
                if (cylinder.transform.localScale.x >= 1.02f)
                {
                    GetComponent<MeshRenderer>().enabled = !GetComponent<MeshRenderer>().enabled;
                    spawnAnimHalf = true;
                }  
            }
            else if (spawnAnimHalf)
            {
                cylinder.transform.localScale = Vector3.Lerp(cylinder.transform.localScale, cylinderSmall, interpolationTime);
                if (cylinder.transform.localScale.x <= .004f)
                {
                    cylinder.SetActive(false);
                    cylinder.transform.localScale.Set(cylinder.transform.localScale.x, 0.07489137f, cylinder.transform.localScale.z);
                    spawnAnimHalf = false;
                    justSpawned = false;
                    goalReached = false;
                }
            }
        }
    }

    void screenClick()
    {
        Vector3 mousePos = Input.mousePosition;
        Ray ray = cameraMain.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        //detect if ray has hit the plane
        if (plane.Raycast(ray, out hit, 100.0f)){
            //move target to clicked point on plane
            mouseObject.transform.position = new Vector3(hit.point.x, hit.point.y + .5f, hit.point.z);
        }   

        /*
        if(Input.GetMouseButtonDown(0)){
            //get mouse position and create a ray from it
            Vector3 mousePos = Input.mousePosition;
            Ray ray = cameraMain.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            //detect if ray has hit the plane
            if (plane.Raycast(ray, out hit, 100.0f)){
                //move target to clicked point on plane
                targetTransform.position = new Vector3(hit.point.x, hit.point.y + .5f, hit.point.z);
            }   
        }

        if(Input.GetMouseButtonDown(1)){
            //get mouse position and create a ray from it
            Vector3 mousePos = Input.mousePosition;
            Ray ray = cameraMain.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            //detect if ray has hit the plane
            if (plane.Raycast(ray, out hit, 100.0f)){
                //spawn object
                newObstacle = Instantiate(obstacle);
                
                //move target to clicked point on plane
                newObstacle.transform.position = new Vector3(hit.point.x, hit.point.y + .5f, hit.point.z);
            }   
        }
        */
    }

    void FixedUpdate()
    {
        
        //conn.velocity = moveDirection * speed * Time.fixedDeltaTime;

        //Vector3 currentPos = conn.position;

        yspeed += Physics.gravity.y * Time.deltaTime;

        Vector3 vel = moveDirection;// * magnitude;
        vel.y = yspeed;

        //transform.Translate(vel * Time.deltaTime);


        //conn.AddForce(vel * Time.deltaTime, ForceMode.Force);

        
        /*
        if(moveDirection != Vector3.zero)
        {
            Quaternion toRotate = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotate, rotationSpeed * Time.deltaTime);
        }*/

        moveInput.y=0;
        //important
        conn.AddForce(moveInput * speed);
    }

    void OnTriggerEnter(Collider other)
        {
            if(other.tag == "deathPlane")
            {
                death();
            }
        }

    void death()
    {
        playerScore -= 100;
        //playerHealth = 0;
        //GetComponents<AudioSource>()[6].Play();
        GetComponent<player>().enabled = false;
        GetComponent<MeshRenderer>().enabled = false;
        Invoke("death2",1);
    }

    void death2()
    {
        conn.velocity = Vector3.zero;
        //GetComponent<MeshRenderer>().enabled = false;
        transform.position = startPos;
        //playerHealth = 6;
        GetComponent<player>().enabled = true;

        justSpawned = true;
        spawnAnimHalf = false;
    }

    void OnCollisionStay()
    {
        colliding = true;
        isGrounded = true;
    }

    void OnCollisionExit()
    {
        colliding = false;
    }
    
}
