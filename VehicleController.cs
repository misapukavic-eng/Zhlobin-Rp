using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VehicleController : MonoBehaviour
{
    public float acceleration=18f, steering=75f, maxSpeed=24f;
    Rigidbody rb;
    void Awake(){rb=GetComponent<Rigidbody>();rb.mass=1250;rb.centerOfMass=new Vector3(0,-.45f,0);}
    void FixedUpdate()
    {
        float throttle=Input.GetAxis("Vertical"), turn=Input.GetAxis("Horizontal");
        if(Mathf.Abs(throttle)>.05f && rb.velocity.magnitude<maxSpeed)
            rb.AddForce(transform.forward*throttle*acceleration,ForceMode.Acceleration);
        if(rb.velocity.magnitude>1.2f)
            transform.Rotate(0,turn*steering*Time.fixedDeltaTime*Mathf.Sign(Vector3.Dot(rb.velocity,transform.forward)),0);
        rb.AddForce(Vector3.down*15f,ForceMode.Acceleration);
    }
}
