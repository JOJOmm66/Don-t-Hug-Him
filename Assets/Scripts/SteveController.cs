using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class SteveController : MonoBehaviour
{
    public float moveSpeed;
    public CharacterController cc;
    public float gravity;
    public float yVelocity;
    public float mouseSentivtiy;
    public float jumpHeight;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        cc = GetComponent<CharacterController>();
    }
    void Update()
    {
        float h= Input.GetAxis("Horizontal");
        float v= Input.GetAxis("Vertical");
        Vector3 moveDir = (transform.forward*v + transform.right*h).normalized;
        if (cc.isGrounded && yVelocity < 0)
        {
            gravity = -20f;
        }
        if (cc.isGrounded && Input.GetButtonDown("Jump"))
        {
            yVelocity = Mathf.Sqrt(-2 * gravity * jumpHeight);
        }
        yVelocity += gravity * Time.deltaTime;
        cc.Move((Vector3.up*yVelocity+moveDir*moveSpeed)*Time.deltaTime);
    }
}
