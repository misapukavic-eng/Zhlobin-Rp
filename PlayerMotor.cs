using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMotor : MonoBehaviour
{
    public Rigidbody body;
    public float moveSpeed=5.2f, sprintSpeed=8f, jumpForce=5f;
    [HideInInspector] public Vector2 mobileMove;
    [HideInInspector] public bool sprintHeld;
    bool jumpRequested;
    bool grounded;
    public Transform view;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) jumpRequested=true;
        if (view==null && Camera.main!=null) view=Camera.main.transform;
    }

    void FixedUpdate()
    {
        Vector2 input=mobileMove;
        if (input.sqrMagnitude<.01f) input=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
        input=Vector2.ClampMagnitude(input,1);
        Vector3 forward=view?Vector3.ProjectOnPlane(view.forward,Vector3.up).normalized:Vector3.forward;
        Vector3 right=view?Vector3.ProjectOnPlane(view.right,Vector3.up).normalized:Vector3.right;
        Vector3 dir=(forward*input.y+right*input.x).normalized;
        float speed=(sprintHeld||Input.GetKey(KeyCode.LeftShift))?sprintSpeed:moveSpeed;
        Vector3 v=body.velocity;
        body.velocity=new Vector3(dir.x*speed,v.y,dir.z*speed);
        if(dir.sqrMagnitude>.02f) transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),Time.fixedDeltaTime*12);
        grounded=Physics.Raycast(transform.position+Vector3.up*.05f,Vector3.down,1.25f);
        if(jumpRequested&&grounded){body.AddForce(Vector3.up*jumpForce,ForceMode.VelocityChange);}
        jumpRequested=false;
    }

    public void Jump() => jumpRequested=true;
}
