using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : MonoBehaviour
{

    public float speed;
    public float rotationSpeed;
    public float jumpSpeed;
    private float yspeed;
    private Rigidbody conn;
    public bool isGrounded;
    public bool doubleJump;
    public bool moonJump;
    private Vector3 moveDirection;
    private Vector3 moveInput;
    private bool colliding;
    public float extraGravity;
    public int playerScore = 0;
    public Vector3 startPos;

    public Camera cameraMain;

    private Vector3 cylinderSize;
    private Vector3 cylinderSmall;
    public bool goalReached = false;
    public bool spawnAnimHalf = false;
    public GameObject cylinder;
    private float interpolationTime;
    public bool justSpawned = true;
    public int powerUp;

    public GameObject Sounds;
    private List<AudioSource> soundList = new List<AudioSource>();
    private bool soundPlayed = false;
    private bool soundPlayed1 = false;

    private Animator skinsAnimator;
    public int activeSkin;

    private GameObject Particles;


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
        Sounds = transform.GetChild(3).gameObject;
        Sounds.GetComponents<AudioSource>(soundList);
        skinsAnimator = GetComponent<Animator>();
        skinsAnimator.SetBool("noMesh", true);
        Particles = transform.GetChild(4).gameObject;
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



        if (powerUp == 1 && Input.GetButtonDown("Jump") && isGrounded || Input.GetButtonDown("Jump") && moonJump)
        {
            //yspeed = jumpSpeed;
            //moveInput.y = yspeed;
            isGrounded = false;

            float velocX = conn.velocity.x;
            float velocZ = conn.velocity.z;
            conn.velocity = new Vector3(velocX, jumpSpeed, velocZ);
            soundList[3].Play();
            //conn.AddForce(new Vector3(0,jumpSpeed,0));
        }

        if (Mathf.Abs(conn.velocity.y) <= 0.001)
        {
            //yspeed = -0.5f;
            isGrounded = true;
        }
        //adds extra gravity when going up or down in the air
        else if(conn.velocity.y > 1 && !colliding || conn.velocity.y < -1 && !colliding)
        {
            isGrounded = false;
            conn.AddForce(new Vector3(0,-extraGravity * Time.deltaTime,0));
        }
        //adds force to ramp descent to gain extra velocity
        else if (conn.velocity.y < -1 && colliding)
        {
            //isGrounded = false;
            conn.AddForce(new Vector3(0,-extraGravity/2 * Time.deltaTime,0));
        }

        if (!GetComponent<MeshRenderer>().enabled) {
            skinsAnimator.SetBool("noMesh", true);
            transform.GetChild(1).gameObject.SetActive(false);
        }
        else
        {
            skinsAnimator.SetBool("noMesh", false);
            if (powerUp != 0)
            {
                transform.GetChild(1).gameObject.SetActive(true);
            }
        }

        spawnAnim(justSpawned);
        spawnAnim(goalReached);
    }

    private void spawnAnim(bool spawnOrGoal)
    {
        if (spawnOrGoal)
        {
            if (justSpawned && !soundPlayed) {
                soundList[5].Play();
                soundPlayed = true;
            }
            else if(goalReached && !soundPlayed)
            {
                soundList[2].Play();
                soundPlayed = true;
            }

            interpolationTime = Mathf.Clamp01(interpolationTime + Time.deltaTime *.01f);
            //cylinder.transform.Rotate(0.0f, 0.0f, 0.0f, Space.World);
            if (!spawnAnimHalf)
            {
                //cylinder.SetActive(true);
                cylinder.GetComponent<MeshRenderer>().enabled = true;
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
                    //cylinder.SetActive(false);
                    cylinder.GetComponent<MeshRenderer>().enabled = false;
                    cylinder.transform.localScale.Set(cylinder.transform.localScale.x, 0.07489137f, cylinder.transform.localScale.z);
                    spawnAnimHalf = false;
                    justSpawned = false;
                    goalReached = false;
                    soundPlayed = false;
                }
            }
        }
    }


    void FixedUpdate()
    {
        
        //conn.velocity = moveDirection * speed * Time.fixedDeltaTime;

        //Vector3 currentPos = conn.position;


        //yspeed += Physics.gravity.y * Time.deltaTime;

        //Vector3 vel = moveDirection;// * magnitude;
        //vel.y = yspeed;

        moveInput.y=0;

        if (Input.GetKey(KeyCode.LeftShift))
        {
            conn.AddForce(moveInput * (speed / 3));
        }
        else
        {
            //important
            conn.AddForce(moveInput * speed * Time.deltaTime *50);
        }
    }

    void OnTriggerEnter(Collider other)
        {
            if(other.tag == "deathPlane" && !goalReached)
            {
                death();
            }
        }

    void death()
    {
        playerScore -= 100;
        //playerHealth = 0;
        if (!soundPlayed1)
        {
            soundList[0].Play(); soundPlayed1 = true;
        }

        powerUp = 0;
        transform.GetChild(1).gameObject.SetActive(false);
        GetComponent<SphereCollider>().enabled = false;
        skinsAnimator.SetBool("noMesh", true);
        Particles.SetActive(true);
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

        soundPlayed1 = false;
        GetComponent<SphereCollider>().enabled = true;
        Particles.SetActive(false);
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
