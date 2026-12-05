using UnityEngine;
using UnityEngine.UIElements;

public class MonsterMove : MonoBehaviour
{
    public Transform targetLocation;
    public float moveSpeed;
    public float stopDistance;
    void Update()
    {
        if (targetLocation == null) return;
        Vector3 moveDirection = targetLocation.position - transform.position;
        moveDirection.y = 0;
        float dist = moveDirection.magnitude;
        if (dist <=stopDistance) return;
        Vector3 dir = moveDirection/dist;
        Quaternion look = Quaternion.LookRotation(dir);
        this.transform.rotation = Quaternion.Slerp(transform.rotation, look, 10f * Time.deltaTime);
        this.transform.Translate(dir*moveSpeed*Time.deltaTime,Space.World);
    }
}
