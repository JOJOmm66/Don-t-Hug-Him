using UnityEngine;

public class PlayerControlFlashLight : MonoBehaviour
{
    public GameObject hand;
    public bool isPick=false;
    public bool isOpen=false;
    public Light light=null;
    public Camera camera;
    public GameObject held;
    public void PickFlashLight(GameObject flashLight)
    {
        flashLight.transform.position=hand.transform.position;
        flashLight.transform.SetParent(hand.transform);
        held = flashLight;
        light=flashLight.GetComponentInChildren<Light>();
        isPick = true;
    }
    void Awake()
    {
    }
    void Update()
    {
        if(isPick)
        {
            if (Input.GetMouseButtonDown(0))
            {
                isOpen = !isOpen;
                light.enabled = isOpen;
            }
        }
    }
    void LateUpdate()
    {
        if (light == null&&held==null) return;
        held.transform.rotation=camera.transform.rotation*Quaternion.Euler(-90,0,0);
    }
}
