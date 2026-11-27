using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyMarble : MonoBehaviour
{
    public Transform playerTF;
    public float speed;
    public float satRadius;
    private Rigidbody conn;
    private Vector3 enemyVeloc;
    private Vector3 startPos;

    // Start is called before the first frame update
    void Start()
    {
        conn = GetComponent<Rigidbody>();
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        KinematicArrive();
    }

    private void KinematicArrive()
    {

        // Create vector from character to target
        Vector3 towardsTarget = playerTF.position - transform.position;

        // Check to see if the character is close enough to the target
        if (towardsTarget.magnitude <= satRadius)
        {
            // Close enough to stop
            return;
        }

        // Normalize vector so we only use the direction
        towardsTarget = towardsTarget.normalized;

        // Face the target
        //Quaternion targetRotation = Quaternion.LookRotation(towardsTarget);
        //transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, 0.01f);

        // Move along our forward vector (the direction we're facing)
        //Vector3 newPosition = transform.position;
        //newPosition += transform.forward * speed * Time.deltaTime;
        enemyVeloc = towardsTarget * speed * Time.deltaTime;
        conn.AddForce(new Vector3(enemyVeloc.x, 0f, enemyVeloc.z));
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "deathPlane")
        {
            death();
        }
    }

    void death()
    {
        GetComponent<enemyMarble>().enabled = false;
        GetComponent<MeshRenderer>().enabled = false;
        Invoke("death2", 10);
    }

    void death2()
    {
        conn.velocity = Vector3.zero;
        GetComponent<MeshRenderer>().enabled = true;
        transform.position = startPos;
        //playerHealth = 6;
        GetComponent<enemyMarble>().enabled = true;
        conn.velocity = Vector3.zero;
    }



}
