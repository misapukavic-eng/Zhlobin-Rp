using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset=new Vector3(0,5.2f,-7.5f);
    public float smooth=8f;
    void LateUpdate()
    {
        if(!target)return;
        Vector3 desired=target.position+target.TransformDirection(offset);
        transform.position=Vector3.Lerp(transform.position,desired,Time.deltaTime*smooth);
        transform.LookAt(target.position+Vector3.up*1.1f);
    }
}
