using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainCamerController : MonoBehaviour
{
    public float sensitivityX;
    public float sensitivityY;
    public Transform playerBody;
    public float pitch;
    public float maxPitch;
    public float minPitch;
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivityX;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivityY;
        playerBody.Rotate(0,mouseX,0);
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        transform.localRotation= Quaternion.Euler(pitch,0,0);
    }
}
