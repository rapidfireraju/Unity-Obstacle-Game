using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    public Rigidbody rb;

    public float sidewaysForce = 500f;
    public float forwardForce = 2000f;

    // Update is called once per frame
    void Update()
    {   
       
        rb.AddForce(0, 0, forwardForce * Time.deltaTime,ForceMode.VelocityChange);

        if (Input.GetKey("d"))
            rb.AddForce(sidewaysForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);

        if (Input.GetKey("a"))
            rb.AddForce(-sidewaysForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);

       
    }
}
