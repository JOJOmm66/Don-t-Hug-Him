using UnityEngine;
using UnityEngine.UIElements;

public class MonsterMove : MonoBehaviour
{
    public Transform targetLocation;
    public float moveSpeed;
    void Update()
    {
        Vector3 moveDirection = targetLocation.position - transform.position;
        moveDirection.y = 0;
        moveDirection=moveDirection.normalized;
        this.transform.LookAt(new Vector3(targetLocation.position.x,this.transform.position.y,targetLocation.position.z));
        this.transform.Translate(moveDirection*moveSpeed*Time.deltaTime,Space.World);
    }
}
